using System.Collections.Concurrent;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed record BatchCutlistUpload(string FileName, string OriginalFileName, string Fingerprint, byte[] Payload)
{
    internal string? ServerScope { get; init; }
    internal string? RangeFingerprint { get; init; }
    internal string? RecordingFingerprint { get; init; }
    internal string? LegacyDocumentFingerprint { get; init; }
    internal bool IsRevision { get; init; }
    internal bool IsLegacyRevision { get; init; }
}

internal sealed class CutlistUploadHistory
{
    private readonly string _directory;
    private readonly ConcurrentDictionary<string, byte> _owned = new();
    private readonly ConcurrentDictionary<string, byte> _uploaded = new();
    private readonly ConcurrentDictionary<string, byte> _legacyRevisions = new();
    private readonly ConcurrentDictionary<string, byte> _legacyBaselines = new();
    private readonly ConcurrentDictionary<string, string> _origins = new();

    internal CutlistUploadHistory(string? directory = null) =>
        _directory = directory ?? Path.Combine(Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!,
            "cutlist-upload-history");

    internal void RememberOwn(CutlistDocument document) => Remember(Fingerprint(document), ".own", _owned);

    internal void RememberUploaded(string fingerprint) => Remember(fingerprint, ".uploaded", _uploaded);

    internal bool WasUploaded(string fingerprint) => Contains(fingerprint, ".uploaded", _uploaded);

    internal bool WasUploaded(BatchCutlistUpload upload) => WasUploaded(upload.Fingerprint) ||
        upload.LegacyDocumentFingerprint is { } legacy && WasUploaded(legacy) ||
        upload.RangeFingerprint is { } range && WasUploaded(range) && !WasUploaded(VersionedRange(range)) &&
            (!Contains(upload.Fingerprint, ".revision", _legacyRevisions) || Contains(upload.Fingerprint, ".baseline", _legacyBaselines));

    // Keep the older range proof for B3/storage. A version-aware range proof is created
    // only after a confirmed upload; legacy range-only history remains conservative.
    internal void RememberUploaded(BatchCutlistUpload upload)
    {
        RememberUploaded(upload.Fingerprint);
        if (upload.RangeFingerprint is { } range)
        {
            if (!WasUploaded(range)) RememberUploaded(VersionedRange(range));
            RememberUploaded(range);
        }
        if (upload.RecordingFingerprint is { } recording) RememberUploaded(recording);
    }

    internal bool IsOwn(CutlistDocument document) => Contains(Fingerprint(document), ".own", _owned);

    // Bind a confirmed own publication to the actual account, server entry,
    // semantic revision, author and retained template origin. Older generic
    // duplicate markers were deliberately not author/ID-bound.
    internal void RememberOwnServerPublication(CutlistRatingSource source, CutlistDocument document)
    {
        if (!IsOwn(document) || !CutlistServerOwnership.SameAuthor(source.Author, document.Info.Author)) return;
        var origin = ReadForeignOrigin(document);
        if (origin == CutlistRangeSnapshot.Fingerprint(document.Cuts)) return;
        var target = Marker(ServerOwnershipKey(source, document), ".server-own");
        var temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(temp, origin ?? "-");
            File.Move(temp, target, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("Server-Eigentumsnachweis konnte nicht gespeichert werden: {0}", error.GetType().Name);
        }
        finally
        {
            try { File.Delete(temp); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    internal void RememberOwnServerPublication(BatchCutlistUpload upload, string personalServerUrl, string id)
    {
        // This method is called only after confirmed transmission. A history-only
        // marker, failed upload or foreign template does not acquire ownership.
        try
        {
            var document = CutlistFileReader.ReadBytes(upload.Payload);
            var source = CutlistRatingSource.Create(personalServerUrl, id, document.Info.Author ?? "", upload.FileName);
            if (source is not null) RememberOwnServerPublication(source, document);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or FormatException or ArgumentException)
        {
            System.Diagnostics.Trace.TraceWarning("Server-Eigentumsnachweis konnte nicht zugeordnet werden: {0}", error.GetType().Name);
        }
    }

    internal bool TryReadOwnServerPublication(CutlistRatingSource source, CutlistDocument document, out string? origin)
    {
        origin = null;
        if (!CutlistServerOwnership.SameAuthor(source.Author, document.Info.Author)) return false;
        try
        {
            var stored = File.ReadAllText(Marker(ServerOwnershipKey(source, document), ".server-own"));
            if (stored == "-") return true;
            if (stored.Length != 64 || !stored.All(Uri.IsHexDigit)) return false;
            origin = stored;
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return false; }
    }

    private static string ServerOwnershipKey(CutlistRatingSource source, CutlistDocument document) =>
        CutlistRangeSnapshot.Hash("server-own-v1\n" + source.Key + "\n" +
            PublishedVersion(document, ServerScope(source.PersonalServerUrl)) + "\n" +
            document.Info.Author?.Trim().ToUpperInvariant());

    internal string? ReadForeignOrigin(CutlistDocument document)
    {
        var fingerprint = Fingerprint(document);
        if (_origins.TryGetValue(fingerprint, out var key)) return key;
        try
        {
            var stored = File.ReadAllText(Marker(fingerprint, ".origin"));
            return stored.Length == 64 && stored.All(Uri.IsHexDigit) ? stored : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return null; }
    }

    internal bool RememberForeignOrigin(CutlistDocument document, string key)
    {
        var fingerprint = Fingerprint(document);
        _origins[fingerprint] = key;
        var target = Marker(fingerprint, ".origin");
        var temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(temporary, key);
            File.Move(temporary, target, overwrite: true);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("Herkunft der Cutlist nur für diese Sitzung erfasst: {0}", error.Message);
            return false;
        }
        finally
        {
            try { File.Delete(temporary); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    internal static string ServerScope(string url) => CutlistRangeSnapshot.Hash(new Uri(url).AbsoluteUri);

    internal static string PublishedStand(CutlistDocument document, string serverScope) =>
        PublishedStand(document.General.ApplyToFile, document.General.OriginalFileSizeBytes,
            CutlistRangeSnapshot.Fingerprint(document.Cuts), serverScope);

    internal static string PublishedStand(string source, long? sourceSize, string rangeKey, string serverScope) =>
        CutlistRangeSnapshot.Hash(FormattableString.Invariant(
            $"{serverScope}\n{Path.GetFileName(source).ToUpperInvariant()}\n{sourceSize}\n{rangeKey}"));

    private static string VersionedRange(string range) => CutlistRangeSnapshot.Hash("versioned-range-v1\n" + range);

    private static string Recording(string source, long? size, string scope) =>
        CutlistRangeSnapshot.Hash(FormattableString.Invariant($"recording-v1\n{scope}\n{Path.GetFileName(source).ToUpperInvariant()}\n{size}"));

    // Only meaningful published information (not local filename, application build,
    // chosen cutter or equivalent interval partitioning) defines a new version.
    internal static string PublishedVersion(CutlistDocument document, string scope)
    {
        var info = document.Info;
        return CutlistRangeSnapshot.Hash("cutlist-version-v1\n" + PublishedStand(document, scope) + "\n" +
            JsonSerializer.Serialize(new
            {
                Title = Normalize(info.SuggestedMovieName), Comment = Normalize(info.UserComment),
                info.RatingByAuthor, info.EpgError, Content = Normalize(info.ActualContent),
                info.MissingBeginning, info.MissingEnding, info.MissingVideo, info.MissingAudio, info.OtherError,
                ErrorDescription = Normalize(info.OtherErrorDescription),
            }));

        static string Normalize(string? value) => (value ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Trim();
    }

    internal BatchCutlistUpload CreateUpload(string path, CutlistDocument document, string scope,
        params CutlistDocument?[] predecessors)
    {
        var range = PublishedStand(document, scope);
        var recording = Recording(document.General.ApplyToFile, document.General.OriginalFileSizeBytes, scope);
        var preceded = WasUploaded(recording) || WasUploaded(range) || predecessors.Any(previous => previous is not null &&
            string.Equals(Path.GetFileName(previous.General.ApplyToFile), Path.GetFileName(document.General.ApplyToFile), StringComparison.OrdinalIgnoreCase) &&
            previous.General.OriginalFileSizeBytes == document.General.OriginalFileSizeBytes &&
            HasPublishedRanges(previous.General.ApplyToFile, previous.General.OriginalFileSizeBytes,
                CutlistRangeSnapshot.Fingerprint(previous.Cuts), scope, previous));
        var version = PublishedVersion(document, scope);
        return new(Path.GetFileName(path), document.General.ApplyToFile, version,
            CutlistServerUploadPayloadFactory.CreateBytes(document))
        {
            ServerScope = scope, RangeFingerprint = range, RecordingFingerprint = recording,
            LegacyDocumentFingerprint = Fingerprint(document), IsRevision = preceded,
            IsLegacyRevision = Contains(version, ".revision", _legacyRevisions),
        };
    }

    // Older builds stored only the range identity. Keep their default duplicate
    // protection, but acknowledge a deliberate edit of an identified own local
    // prior document at save time. Never unlock all versions of that range.
    internal void RegisterLegacyRevision(CutlistDocument document, string scope, params CutlistDocument?[] predecessors)
    {
        var range = PublishedStand(document, scope);
        if (!WasUploaded(range) || WasUploaded(VersionedRange(range)) || !IsOwn(document) ||
            ReadForeignOrigin(document) == CutlistRangeSnapshot.Fingerprint(document.Cuts)) return;
        var version = PublishedVersion(document, scope);
        if (Contains(version, ".baseline", _legacyBaselines) || WasUploaded(version)) return;
        var previous = predecessors.FirstOrDefault(prior => prior is not null && IsOwn(prior) &&
            ReadForeignOrigin(prior) != CutlistRangeSnapshot.Fingerprint(prior.Cuts) &&
            PublishedStand(prior, scope) == range && PublishedVersion(prior, scope) != version);
        if (previous is null) return;
        var baseline = PublishedVersion(previous, scope);
        if (!Contains(baseline, ".revision", _legacyRevisions)) Remember(baseline, ".baseline", _legacyBaselines);
        Remember(version, ".revision", _legacyRevisions);
    }

    // Keep evidence of an earlier publication across an explicit local save.
    // This does not mark the new version as uploaded.
    internal void RememberPriorPublication(BatchCutlistUpload upload)
    {
        if (upload.IsRevision && upload.RecordingFingerprint is { } recording)
            RememberUploaded(recording);
    }

    internal bool HasPublishedRanges(string source, long? sourceSize, string rangeKey, string? serverScope,
        params CutlistDocument?[] knownDocuments)
    {
        if (serverScope is not null && WasUploaded(PublishedStand(source, sourceSize, rangeKey, serverScope)))
            return true;

        return knownDocuments.Any(document => document is not null &&
            string.Equals(Path.GetFileName(document.General.ApplyToFile), Path.GetFileName(source), StringComparison.OrdinalIgnoreCase) &&
            document.General.OriginalFileSizeBytes == sourceSize &&
            CutlistRangeSnapshot.Fingerprint(document.Cuts) == rangeKey && WasUploaded(Fingerprint(document)));
    }

    internal BatchCutlistUpload? CaptureOwn(string path, CutlistDocument document, string? serverScope = null,
        params CutlistDocument?[] predecessors)
    {
        var fingerprint = Fingerprint(document);
        if (!Contains(fingerprint, ".own", _owned) || ReadForeignOrigin(document) == CutlistRangeSnapshot.Fingerprint(document.Cuts))
            return null;
        var upload = serverScope is null
            ? new BatchCutlistUpload(Path.GetFileName(path), document.General.ApplyToFile, fingerprint,
                CutlistServerUploadPayloadFactory.CreateBytes(document))
            : CreateUpload(path, document, serverScope, predecessors);
        return WasUploaded(upload) ? null : upload;
    }

    internal FileStream AcquireUploadLock(string fingerprint)
    {
        Directory.CreateDirectory(_directory);
        return new FileStream(Marker(fingerprint, ".lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    internal static string Fingerprint(CutlistDocument document) =>
        Convert.ToHexString(SHA256.HashData(CutlistFileWriter.CreateBytes(document)));

    private string Marker(string fingerprint, string extension) => Path.Combine(_directory, fingerprint + extension);

    private bool Contains(string fingerprint, string extension, ConcurrentDictionary<string, byte> cache) =>
        cache.ContainsKey(fingerprint) || File.Exists(Marker(fingerprint, extension));

    private void Remember(string fingerprint, string extension, ConcurrentDictionary<string, byte> cache)
    {
        cache.TryAdd(fingerprint, 0);
        try
        {
            Directory.CreateDirectory(_directory);
            using var marker = new FileStream(Marker(fingerprint, extension), FileMode.OpenOrCreate,
                FileAccess.Write, FileShare.ReadWrite);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("Cutlist-Uploadstatus konnte nur für diese Sitzung gespeichert werden: {0}",
                exception.Message);
        }
    }
}

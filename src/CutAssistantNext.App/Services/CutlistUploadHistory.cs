using System.Collections.Concurrent;
using System.IO;
using System.Security.Cryptography;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed record BatchCutlistUpload(string FileName, string OriginalFileName, string Fingerprint, byte[] Payload)
{
    internal string? ServerScope { get; init; }
}

internal sealed class CutlistUploadHistory
{
    private readonly string _directory;
    private readonly ConcurrentDictionary<string, byte> _owned = new();
    private readonly ConcurrentDictionary<string, byte> _uploaded = new();
    private readonly ConcurrentDictionary<string, string> _origins = new();

    internal CutlistUploadHistory(string? directory = null) =>
        _directory = directory ?? Path.Combine(Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!,
            "cutlist-upload-history");

    internal void RememberOwn(CutlistDocument document) => Remember(Fingerprint(document), ".own", _owned);

    internal void RememberUploaded(string fingerprint) => Remember(fingerprint, ".uploaded", _uploaded);

    internal bool WasUploaded(string fingerprint) => Contains(fingerprint, ".uploaded", _uploaded);

    internal bool IsOwn(CutlistDocument document) => Contains(Fingerprint(document), ".own", _owned);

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

    internal BatchCutlistUpload? CaptureOwn(string path, CutlistDocument document, string? serverScope = null)
    {
        var fingerprint = Fingerprint(document);
        if (!Contains(fingerprint, ".own", _owned) || (serverScope is not null && WasUploaded(fingerprint)))
            return null;
        return new(Path.GetFileName(path), document.General.ApplyToFile,
            serverScope is null ? fingerprint : PublishedStand(document, serverScope),
            CutlistServerUploadPayloadFactory.CreateBytes(document)) { ServerScope = serverScope };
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

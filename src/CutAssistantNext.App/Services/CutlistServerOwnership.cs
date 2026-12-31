using System.IO;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

/// <summary>Connects a downloaded own revision to the concrete local ownership and publication evidence.</summary>
internal static class CutlistServerOwnership
{
    internal sealed record Proof(string? ForeignOrigin);

    internal static async Task<Proof?> ResolveAsync(CutlistDocument document, CutlistRatingSource? source,
        string mediaPath, long? size, string? ownDirectory, CutlistUploadHistory history,
        CancellationToken token)
    {
        if (size is null || size != document.General.OriginalFileSizeBytes ||
            !string.Equals(Path.GetFileName(mediaPath), document.General.ApplyToFile, StringComparison.OrdinalIgnoreCase))
            return null;
        var range = CutlistRangeSnapshot.Fingerprint(document.Cuts);
        var origin = history.ReadForeignOrigin(document);
        if (origin == range) return null;
        if (history.IsOwn(document)) return new(origin);
        // A server can omit tool options, reorder fields and add its own metadata.
        // Neither the display author nor the range/recording duplicate markers
        // alone are sufficient to infer ownership of that rewritten document.
        if (source is null || !SameAuthor(source.Author, document.Info.Author)) return null;
        if (history.TryReadOwnServerPublication(source, document, out var recordedOrigin))
            return recordedOrigin == range || origin is not null && origin != recordedOrigin ? null : new(recordedOrigin);

        var scope = CutlistUploadHistory.ServerScope(source.PersonalServerUrl);
        var exactPublication = history.WasUploaded(CutlistUploadHistory.PublishedVersion(document, scope));
        // A range-only publication marker cannot identify a specific editorial revision.
        // Older versions left the own marker under the original local document's
        // fingerprint. Look only in the usual directories for copies of this
        // exact recording, including the numbered copies saved by the user.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        var scanToken = timeout.Token;
        try
        {
            return await Task.Run(async () =>
            {
                var mediaName = Path.GetFileName(mediaPath);
                var directories = new[] { ownDirectory, Path.GetDirectoryName(mediaPath) }
                    .OfType<string>().Where(Path.IsPathFullyQualified)
                    .Select(path => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)))
                    .Distinct(StringComparer.OrdinalIgnoreCase);
                Proof? found = null;
                foreach (var directory in directories)
                {
                    if (!Directory.Exists(directory)) continue;
                    foreach (var path in Directory.EnumerateFiles(directory, mediaName + "*.cutlist", SearchOption.TopDirectoryOnly))
                    {
                        scanToken.ThrowIfCancellationRequested();
                        CutlistDocument? local;
                        try
                        {
                            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) continue;
                            var bytes = await LocalCutlistDiscoveryService.ReadExactAsync(path, scanToken);
                            local = bytes is null ? null : CutlistFileReader.ReadBytes(bytes, maximumCuts: 10000);
                        }
                        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
                        {
                            continue;
                        }
                        if (local is null || !SameOwnRevision(local, document)) continue;
                        var localOrigin = history.ReadForeignOrigin(local);
                        if (localOrigin == range) return null; // known foreign template, even if a duplicate marker exists
                        var knownOwn = history.IsOwn(local);
                        var legacyPublication = history.WasUploaded(CutlistUploadHistory.Fingerprint(local));
                        if (!knownOwn || !(exactPublication || legacyPublication)) continue;
                        if (origin is not null && origin != localOrigin || found is not null && found.ForeignOrigin != localOrigin)
                            return null;
                        found = new(localOrigin);
                    }
                }
                return found;
            }, scanToken).WaitAsync(scanToken);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested) { return null; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    internal static bool SameOwnRevision(CutlistDocument first, CutlistDocument second) =>
        string.Equals(first.General.ApplyToFile, second.General.ApplyToFile, StringComparison.OrdinalIgnoreCase) &&
        first.General.OriginalFileSizeBytes is not null &&
        first.General.OriginalFileSizeBytes == second.General.OriginalFileSizeBytes &&
        !CutlistFrameRateConversion.IsMismatch(first.General.FramesPerSecond, second.General.FramesPerSecond) &&
        SameAuthor(first.Info.Author, second.Info.Author) &&
        CutlistUploadHistory.PublishedVersion(first, "") == CutlistUploadHistory.PublishedVersion(second, "");

    internal static bool SameAuthor(string? first, string? second) => !string.IsNullOrWhiteSpace(first) &&
        string.Equals(first.Trim(), second?.Trim(), StringComparison.OrdinalIgnoreCase);
}

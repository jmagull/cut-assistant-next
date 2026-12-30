using System.IO;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Compatibility;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed class LocalCutlistCandidate
{
    private readonly byte[] _bytes;
    internal LocalCutlistCandidate(string path, byte[] bytes)
    {
        Paths = new List<string> { path };
        _bytes = (byte[])bytes.Clone();
    }

    internal List<string> Paths { get; }
    internal bool HasContent(byte[] bytes) => _bytes.AsSpan().SequenceEqual(bytes);
    internal bool HasSameContent(LocalCutlistCandidate other) => _bytes.AsSpan().SequenceEqual(other._bytes);
    internal CutlistDocument ReadDocument() => CutlistFileReader.ReadBytes(_bytes, maximumCuts: 10000);
}

internal sealed record CutlistSourceResult(IReadOnlyList<CutlistResultRow> Rows, string Status, bool HasIssue = false);

internal sealed class LocalCutlistDiscoveryService
{
    internal const int MaximumFileBytes = 4 * 1024 * 1024;
    private readonly Func<string, CancellationToken, Task<byte[]?>> _read;
    private readonly TimeSpan _timeout;

    internal LocalCutlistDiscoveryService(Func<string, CancellationToken, Task<byte[]?>>? read = null,
        TimeSpan? timeout = null)
    {
        _read = read ?? ReadExactAsync;
        _timeout = timeout ?? TimeSpan.FromSeconds(5);
    }

    // Batch-CAN continues to probe its previous exact/same-quality paths.
    internal static IReadOnlyList<string> CandidatePaths(string originalPath, string? configuredDirectory) =>
        BuildCandidatePaths(originalPath, configuredDirectory, CutlistRecordingIdentity.SearchVariants(originalPath)
            .Where(variant => !CutlistRecordingIdentity.ChangesQuality(CutlistRecordingIdentity.Compare(originalPath, variant))));

    private static IReadOnlyList<string> BuildCandidatePaths(string originalPath, string? configuredDirectory,
        IEnumerable<string> variants)
    {
        var original = Path.GetFullPath(originalPath);
        var names = new List<string> { CutlistFileName.FromOriginal(original) };
        names.AddRange(variants.Select(CutlistFileName.FromOriginal));
        var directories = new List<string>();
        foreach (var directory in new[] { configuredDirectory, Path.GetDirectoryName(original) })
        {
            if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathFullyQualified(directory.Trim())) continue;
            try
            {
                var normalized = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory.Trim()));
                if (!directories.Contains(normalized, StringComparer.OrdinalIgnoreCase)) directories.Add(normalized);
            }
            catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException) { }
        }
        return directories.SelectMany(directory => names.Select(name => Path.Combine(directory, name))).ToArray();
    }

    internal async Task<CutlistSourceResult> SearchAsync(CutlistMediaContext context, string? configuredDirectory,
        CancellationToken cancellationToken = default)
    {
        // Interactive search always includes every compatible quality, unlike Batch-CAN's path probes.
        var paths = BuildCandidatePaths(context.FilePath, configuredDirectory,
            CutlistRecordingIdentity.SearchVariants(context.FilePath));
        var discoveryErrors = new List<string>();
        if (CutlistRecordingIdentity.IndividualizedSearchText(context.FilePath) is { } stem)
        {
            var discovered = await Task.WhenAll(paths.Select(Path.GetDirectoryName).OfType<string>()
                .Distinct(StringComparer.OrdinalIgnoreCase).Select(DiscoverAsync));
            paths = paths.Concat(discovered.SelectMany(result => result.Paths))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            discoveryErrors.AddRange(discovered.Select(result => result.Error).OfType<string>());

            async Task<(IReadOnlyList<string> Paths, string? Error)> DiscoverAsync(string directory)
            {
                try
                {
                    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    timeout.CancelAfter(_timeout);
                    var scanToken = timeout.Token;
                    var found = await Task.Run(() => Directory.EnumerateFiles(directory, stem + "*.cutlist", SearchOption.TopDirectoryOnly)
                        .Where(path =>
                        {
                            scanToken.ThrowIfCancellationRequested();
                            var name = CutlistRecordingIdentity.CutlistSourceName(Path.GetFileName(path));
                            var match = CutlistRecordingIdentity.CompareSearchCandidate(context.FilePath, name);
                            return CutlistRecordingIdentity.CanOffer(match);
                        }).OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray(), scanToken).WaitAsync(scanToken);
                    return (found, null);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    return ([], $"Zeitlimit bei lokaler Vorlagensuche: {directory}");
                }
                catch (DirectoryNotFoundException) { return ([], null); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    return ([], $"Lokale Vorlagensuche unvollständig: {directory} – {error.Message}");
                }
            }
        }
        cancellationToken.ThrowIfCancellationRequested();
        using var readSlots = new SemaphoreSlim(8);
        var reads = paths.Select(async path =>
        {
            await readSlots.WaitAsync(cancellationToken);
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(_timeout);
                var bytes = await Task.Run(() => _read(path, timeout.Token), timeout.Token).WaitAsync(timeout.Token);
                if (bytes is null) return (Candidate: (LocalCutlistCandidate?)null, Error: (string?)null);
                if (bytes.Length > MaximumFileBytes) throw new InvalidDataException("Die Cutlist ist größer als 4 MiB.");
                return (Candidate: new LocalCutlistCandidate(path, bytes), Error: (string?)null);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return (Candidate: (LocalCutlistCandidate?)null, Error: $"Zeitlimit beim Lesen: {path}");
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                return (Candidate: (LocalCutlistCandidate?)null, Error: $"Nicht lesbar: {path} – {error.Message}");
            }
            finally { readSlots.Release(); }
        });
        var results = await Task.WhenAll(reads);
        cancellationToken.ThrowIfCancellationRequested();
        var rows = new List<CutlistResultRow>();
        foreach (var result in results)
        {
            if (result.Candidate is not { } candidate) continue;
            var row = CutlistResultRow.FromLocal(candidate, context);
            var duplicate = rows.FirstOrDefault(existing => existing.CanLoad == row.CanLoad &&
                existing.RecordingMatch == row.RecordingMatch && existing.Local?.HasSameContent(candidate) == true);
            if (duplicate?.Local is not null)
            {
                duplicate.Local.Paths.AddRange(candidate.Paths);
                continue;
            }
            rows.Add(row);
        }
        var errors = discoveryErrors.Concat(results.Select(result => result.Error).OfType<string>()).ToArray();
        var alternativeCount = rows.Count(row => row.IsAlternative);
        var status = $"{rows.Count} Treffer ({alternativeCount} alternativ)";
        return new CutlistSourceResult(rows, status +
            (errors.Any() ? " · " + string.Join("; ", errors) : string.Empty), errors.Any());
    }

    internal static async Task<byte[]?> ReadExactAsync(string path, CancellationToken cancellationToken)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
            if (stream.Length > MaximumFileBytes) throw new InvalidDataException("Die Cutlist ist größer als 4 MiB.");
            using var content = new MemoryStream();
            var buffer = new byte[8192];
            int count;
            while ((count = await stream.ReadAsync(buffer, cancellationToken)) != 0)
            {
                if (content.Length + count > MaximumFileBytes) throw new InvalidDataException("Die Cutlist ist größer als 4 MiB.");
                content.Write(buffer, 0, count);
            }
            return content.ToArray();
        }
        catch (FileNotFoundException) { return null; }
    }
}

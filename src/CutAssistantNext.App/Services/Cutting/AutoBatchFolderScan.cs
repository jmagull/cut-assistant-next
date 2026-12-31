using System.IO;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record AutoBatchFolderFile(string Path, DateTime LastWriteTimeUtc);
internal sealed record AutoBatchFolderSnapshot(string Directory, IReadOnlyList<AutoBatchFolderFile> Files, string? Error);

internal static class AutoBatchFolderScan
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".avi"
    };

    internal static AutoBatchFolderSnapshot Read(string? configuredDirectory, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(configuredDirectory))
            return new("", [], "Bitte den Quellordner unter Einstellungen → Standardordner festlegen.");

        try
        {
            if (!Path.IsPathFullyQualified(configuredDirectory))
                return new(configuredDirectory, [], "Der eingestellte Quellordner ist kein vollständiger Pfad.");
            var folder = Path.GetFullPath(configuredDirectory);
            var files = new List<AutoBatchFolderFile>();
            foreach (var file in new DirectoryInfo(folder).EnumerateFiles())
            {
                token.ThrowIfCancellationRequested();
                if (Extensions.Contains(file.Extension))
                    files.Add(new(file.FullName, file.LastWriteTimeUtc));
            }
            return new(folder, files.DistinctBy(file => file.Path, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(file => file.LastWriteTimeUtc)
                .ThenBy(file => file.Path, StringComparer.OrdinalIgnoreCase).ToArray(), null);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return new(configuredDirectory, [], "Quellordner derzeit nicht verfügbar: " + error.Message);
        }
    }
}

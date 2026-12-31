using System.IO;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record AutoBatchFolderSnapshot(string Directory, IReadOnlyList<string> Files, string? Error);

internal static class AutoBatchFolderScan
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".avi", ".mkv", ".mov", ".ts", ".m2ts", ".mpg", ".mpeg", ".wmv", ".webm"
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
            var files = new List<string>();
            foreach (var path in Directory.EnumerateFiles(folder))
            {
                token.ThrowIfCancellationRequested();
                if (Extensions.Contains(Path.GetExtension(path))) files.Add(path);
            }
            files.Sort(StringComparer.OrdinalIgnoreCase);
            return new(folder, files.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(), null);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return new(configuredDirectory, [], "Quellordner derzeit nicht verfügbar: " + error.Message);
        }
    }
}

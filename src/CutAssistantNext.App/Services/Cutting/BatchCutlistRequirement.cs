using System.IO;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services.Cutting;

internal static class BatchCutlistRequirement
{
    internal static async Task<string?> EnsureSavedAsync(string source, long? sourceSize, CutPlan plan,
        string? currentPath, string? ownDirectory, Func<string?> save)
    {
        var originalName = Path.GetFileName(source);
        var savedPath = await Task.Run(() =>
        {
            if (Matches(currentPath, originalName, sourceSize, plan)) return currentPath;
            if (string.IsNullOrWhiteSpace(ownDirectory) || !Path.IsPathFullyQualified(ownDirectory)) return null;
            var ownPath = Path.Combine(ownDirectory, CutlistFileName.FromOriginal(originalName));
            return Matches(ownPath, originalName, sourceSize, plan) ? ownPath : null;
        });
        if (savedPath is not null) return savedPath;

        var candidate = save();
        if (candidate is null) return null;
        if (!await Task.Run(() => Matches(candidate, originalName, sourceSize, plan)))
            throw new IOException("Der aktuelle Schnittstand konnte nach dem Speichern nicht aus der Cutlist gelesen werden.");
        return candidate;
    }

    internal static bool Matches(string? path, string originalName, long? sourceSize, CutPlan plan) =>
        ReadMatching(path, originalName, sourceSize, plan) is not null;

    internal static CutlistDocument? ReadMatching(string? path, string originalName, long? sourceSize, CutPlan plan)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) return null;
        try
        {
            var document = CutlistFileReader.Read(path);
            if (!string.Equals(Path.GetFileName(document.General.ApplyToFile), originalName, StringComparison.OrdinalIgnoreCase))
                return null;
            if (document.General.OriginalFileSizeBytes is long recordedSize && sourceSize is long currentSize && recordedSize != currentSize)
                return null;

            var expected = CutlistKeepSegmentBuilder.Build(plan);
            return document.Cuts.Count == expected.Count &&
                document.Cuts.Zip(expected).All(pair => pair.First.Start == pair.Second.Start &&
                    pair.First.Duration == pair.Second.Duration) ? document : null;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException
            or FormatException or ArgumentException or OverflowException)
        {
            return null;
        }
    }
}

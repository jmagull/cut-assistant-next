using System.IO;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services.Cutting;

internal enum BatchCutlistStorage { Required, Published, Modified }
internal enum BatchCutlistChoice { Cancel, Save, Direct }
internal sealed record BatchCutlistSelection(string? LocalPath, BatchCutlistStorage? DirectMode = null);

internal static class BatchCutlistRequirement
{
    // Unsaved edits always retain their explicit decision/loss warning,
    // including when the same ranges also occur in a prior upload history.
    internal static BatchCutlistStorage DetermineStorage(bool published, bool editedExisting) =>
        editedExisting ? BatchCutlistStorage.Modified :
        published ? BatchCutlistStorage.Published : BatchCutlistStorage.Required;

    internal static Task<string?> FindSavedAsync(string source, long? sourceSize, CutPlan plan,
        string? currentPath, string? ownDirectory, string? importedPath = null) => Task.Run(() =>
    {
        var originalName = Path.GetFileName(source);
        if (Matches(currentPath, originalName, sourceSize, plan)) return currentPath;
        if (Matches(importedPath, originalName, sourceSize, plan)) return importedPath;
        if (Path.IsPathFullyQualified(source))
            return LocalCutlistDiscoveryService.CandidatePaths(source, ownDirectory)
                .FirstOrDefault(path => Matches(path, originalName, sourceSize, plan));
        if (string.IsNullOrWhiteSpace(ownDirectory) || !Path.IsPathFullyQualified(ownDirectory)) return null;
        var ownPath = Path.Combine(ownDirectory, CutlistFileName.FromOriginal(originalName));
        return Matches(ownPath, originalName, sourceSize, plan) ? ownPath : null;
    });

    internal static async Task<BatchCutlistSelection?> PrepareAsync(string source, long? sourceSize, CutPlan plan,
        string? currentPath, string? ownDirectory, string? importedPath, BatchCutlistStorage mode,
        Func<BatchCutlistStorage, BatchCutlistChoice> choose, Func<string?> save, Func<bool> isCurrent,
        BatchPublishedStoragePreference publishedDefault = BatchPublishedStoragePreference.Ask)
    {
        var savedPath = await FindSavedAsync(source, sourceSize, plan, currentPath, ownDirectory, importedPath);
        if (!isCurrent()) return null;
        if (savedPath is not null) return new(savedPath);

        var choice = mode switch
        {
            BatchCutlistStorage.Required => BatchCutlistChoice.Save,
            BatchCutlistStorage.Published when publishedDefault == BatchPublishedStoragePreference.SaveLocally => BatchCutlistChoice.Save,
            BatchCutlistStorage.Published when publishedDefault == BatchPublishedStoragePreference.EnqueueDirectly => BatchCutlistChoice.Direct,
            _ => choose(mode)
        };
        if (!isCurrent() || choice == BatchCutlistChoice.Cancel) return null;
        if (choice == BatchCutlistChoice.Direct) return new(null, mode);
        var candidate = save();
        if (candidate is null) return null;
        if (!await Task.Run(() => Matches(candidate, Path.GetFileName(source), sourceSize, plan)))
            throw new IOException("Der aktuelle Schnittstand konnte nach dem Speichern nicht aus der Cutlist gelesen werden.");
        return isCurrent() ? new(candidate) : null;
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

            return CutlistRangeSnapshot.Fingerprint(document.Cuts) == CutlistRangeSnapshot.FromPlan(plan).Key
                ? document : null;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException
            or FormatException or ArgumentException or OverflowException)
        {
            return null;
        }
    }
}

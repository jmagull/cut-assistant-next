using System.IO;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Services;

internal static class LocalCutlistImport
{
    internal static bool CanOverwriteSource(string localPath, CutlistRecordingMatch match, bool requiresProtection,
        (bool Own, string? ForeignOrigin) history, string? author, string? defaultAuthor, string? ownDirectory)
    {
        if (match != CutlistRecordingMatch.Exact || requiresProtection) return false;
        if (history.Own) return true;

        // A legacy file can be edited in place without granting upload ownership.
        if (history.ForeignOrigin is not null || string.IsNullOrWhiteSpace(defaultAuthor) ||
            !string.Equals(author?.Trim(), defaultAuthor.Trim(), StringComparison.OrdinalIgnoreCase)) return false;

        var directory = VideoFolderPathResolver.Resolve(ownDirectory);
        return directory.Length > 0 && string.Equals(Path.GetDirectoryName(localPath),
            Path.TrimEndingDirectorySeparator(directory), StringComparison.OrdinalIgnoreCase);
    }

    internal static bool ConfirmAssignment(string currentFilePath, string? applyToFile, Func<string, bool> confirm,
        bool confirmedAlternative = false)
    {
        var match = CutlistRecordingIdentity.CompareSearchCandidate(currentFilePath, applyToFile);
        if (match == CutlistRecordingMatch.Exact ||
            (confirmedAlternative && CutlistRecordingIdentity.IsAlternative(match))) return true;

        var reason = match == CutlistRecordingMatch.Unclear
            ? "Die Herkunft der lokalen Cutlist ist ungeklärt. Die Aufnahmezuordnung lässt sich nicht eindeutig bestätigen."
            : "Die lokale Cutlist nennt einen anderen Originaldateinamen oder eine andere Aufnahmequalität.";
        return confirm(reason + "\n\nCutlist als Vorlage laden? Bitte prüfe die Schnittgrenzen in der aktuellen Aufnahme.");
    }
}

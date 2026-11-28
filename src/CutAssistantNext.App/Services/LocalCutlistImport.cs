namespace CutAssistantNext.App.Services;

internal static class LocalCutlistImport
{
    internal static bool ConfirmAssignment(string currentFilePath, string? applyToFile, Func<string, bool> confirm)
    {
        var match = CutlistRecordingIdentity.Compare(currentFilePath, applyToFile);
        if (match == CutlistRecordingMatch.Exact) return true;

        var reason = match == CutlistRecordingMatch.Unclear
            ? "Die Herkunft der lokalen Cutlist ist ungeklärt. Die Aufnahmezuordnung lässt sich nicht eindeutig bestätigen."
            : "Die lokale Cutlist nennt einen anderen Originaldateinamen oder eine andere Aufnahmequalität.";
        return confirm(reason + "\n\nCutlist als Vorlage laden? Bitte prüfe die Schnittgrenzen in der aktuellen Aufnahme.");
    }
}

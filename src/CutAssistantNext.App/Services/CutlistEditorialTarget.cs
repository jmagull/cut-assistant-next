using System.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

/// <summary>Identifies the loaded own document independently of the current editor ranges.</summary>
internal sealed record CutlistEditorialTarget(string? LocalPath, CutlistDocument Document, byte[]? ServerBytes)
{
    internal static CutlistEditorialTarget? Find(CutlistWorkState work, string? savedPath,
        string source, long? sourceSize, CutlistUploadHistory history)
    {
        var path = savedPath ?? work.ImportedLocalPath;
        var document = work.SavedDocument ?? work.ImportedDocument;
        if (document is null || sourceSize is null || sourceSize != document.General.OriginalFileSizeBytes ||
            !string.Equals(Path.GetFileName(source), document.General.ApplyToFile, StringComparison.OrdinalIgnoreCase))
            return null;
        var range = CutlistRangeSnapshot.Fingerprint(document.Cuts);
        if (history.ReadForeignOrigin(document) == range) return null;
        if (path is not null)
            return string.Equals(path, work.ProtectedLocalPath, StringComparison.OrdinalIgnoreCase)
                ? null : new(path, document, null);
        return work.EditableServerBytes is { } bytes && work.ForeignOrigin != range && history.IsOwn(document)
            ? new(null, document, bytes) : null;
    }
}

using System.IO;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Core.Metadata;
using CutAssistantNext.Cutlists.Compatibility;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed class AutoBatchDecisionRequiredException(string message) : Exception(message);

internal static class AutoBatchPreparation
{
    internal static string? ExclusionReason(string source, MediaAnalysisResult? media = null)
    {
        if (CutlistRecordingIdentity.IndividualizedSearchText(source) is not null)
            return "Individualisierte R-Group-Aufnahme: Auto-Batch-CAN ist für diese Quelle noch nicht freigegeben. Manuell schneiden oder in Batch-CAN einreihen.";
        if (Path.GetExtension(source).Equals(".avi", StringComparison.OrdinalIgnoreCase) ||
            media is not null && AviSourceWarningDetector.IsAvi(media))
            return "AVI-Originalaufnahme: Auto-Batch-CAN ist für diese Quelle noch nicht freigegeben. Manuell schneiden oder in Batch-CAN einreihen.";
        return null;
    }

    internal static async Task ProcessSelectionAsync(IEnumerable<string> paths,
        Func<string, CancellationToken, Task> prepare,
        Action<string, BatchCutStatus, string> record, CancellationToken token)
    {
        foreach (var path in paths.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            token.ThrowIfCancellationRequested();
            try { await prepare(path, token); }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
            catch (AutoBatchDecisionRequiredException error)
            {
                if (!token.IsCancellationRequested) record(path, BatchCutStatus.DecisionRequired, error.Message);
            }
            catch (Exception error)
            {
                if (!token.IsCancellationRequested) record(path, BatchCutStatus.Failed,
                    "Auftrag konnte nicht sicher vorbereitet werden: " + error.Message);
            }
        }
    }

    internal static IReadOnlyList<string> CheckCompatibility(string source, MediaAnalysisResult media,
        CutlistDocument document, CutlistSettings settings)
    {
        var match = CutlistRecordingIdentity.CompareSearchCandidate(source, document.General.ApplyToFile);
        if (!CutlistRecordingIdentity.CanOffer(match))
            throw new InvalidDataException("Die Cutlist passt nicht eindeutig zu dieser Ausstrahlung.");
        var notes = new List<string>();
        var alternative = match != CutlistRecordingMatch.Exact;
        var mismatch = CutlistFileSizeCompatibilityDetector.FindMismatch(document.General.OriginalFileSizeBytes, media.FileSizeBytes);
        if ((alternative || mismatch is not null) && settings.FileSizeLoad != CutlistFileSizeLoadPreference.LoadDirectly)
            throw new AutoBatchDecisionRequiredException("Andere Aufnahmequalität, User-ID, Container oder Dateigröße: Übernahme muss ausdrücklich entschieden werden. Bitte im normalen CAN-Ablauf prüfen oder die Cutlist-Ladeoption bewusst ändern.");
        if (alternative) notes.Add("Alternative Schnittvorlage: Zeitachse und Schnittgrenzen können abweichen. Bitte alle Übergänge persönlich prüfen.");
        if (mismatch is not null) notes.Add("Abweichende Dateigröße – bitte Schnittgrenzen prüfen.");
        if (CutlistFrameRateConversion.IsMismatch(document.General.FramesPerSecond, media.VideoStreams.FirstOrDefault()?.FramesPerSecond))
        {
            if (!CutlistFrameRateConversion.CanConvert(document, media, match))
                throw new InvalidDataException("Die Bildraten können nicht sicher umgerechnet werden.");
            if (settings.FrameRateLoad != CutlistFrameRateLoadPreference.ConvertAndLoad)
                throw new AutoBatchDecisionRequiredException("Bildratenumrechnung erforderlich. Bitte im normalen CAN-Ablauf bestätigen oder die Cutlist-Ladeoption bewusst ändern.");
            notes.Add("Cutlist umgerechnet und geladen. Bitte alle Schnittübergänge prüfen.");
        }
        return notes;
    }

    internal static async Task<BatchCutlistSelection> ResolveStorageAsync(string source, MediaAnalysisResult media,
        CutPlan plan, CutlistImportDocument imported, bool published, CutlistSettings settings,
        VideoFolderSettings folders, CutlistUploadHistory history, CancellationToken token)
    {
        var local = await BatchCutlistRequirement.FindSavedAsync(source, media.FileSizeBytes, plan,
            null, folders.OwnCutlistsDirectory, imported.LocalFilePath);
        token.ThrowIfCancellationRequested();
        if (local is not null) return new(local);
        if (published && settings.PublishedBatchStorage == BatchPublishedStoragePreference.EnqueueDirectly)
            return new(null, BatchCutlistStorage.Published);
        if (published && settings.PublishedBatchStorage == BatchPublishedStoragePreference.SaveLocally &&
            imported.ServerBytes is { } bytes &&
            CutlistRecordingIdentity.CompareSearchCandidate(source, imported.Document.General.ApplyToFile) == CutlistRecordingMatch.Exact &&
            media.FileSizeBytes is { } size && imported.Document.General.OriginalFileSizeBytes == size &&
            CutlistRangeSnapshot.Fingerprint(imported.Document.Cuts) == CutlistRangeSnapshot.FromPlan(plan).Key)
        {
            // Only a byte-identical, exactly matching original server document may
            // be saved unattended. No overwrite or automatic authorship claim.
            return await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();
                var target = CutlistOutputTargetResolver.Resolve(folders.OwnCutlistsDirectory, Path.GetFileName(source));
                if (target.Exists)
                    throw new AutoBatchDecisionRequiredException("Am Cutlist-Ziel liegt bereits eine andere Datei. Bitte bewusst im normalen CAN-Ablauf speichern.");
                if (!history.IsOwn(imported.Document) &&
                    !history.RememberForeignOrigin(imported.Document, CutlistRangeSnapshot.FromPlan(plan).Key))
                    throw new IOException("Die Herkunft der fremden Cutlist konnte nicht dauerhaft gesichert werden.");
                var temporary = target.FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.WriteAllBytes(temporary, bytes);
                    if (!BatchCutlistRequirement.Matches(temporary, Path.GetFileName(source), media.FileSizeBytes, plan))
                        throw new InvalidDataException("Die lokale Kopie entspricht nicht dem vorbereiteten Schnittplan.");
                    token.ThrowIfCancellationRequested();
                    File.Move(temporary, target.FilePath, overwrite: false);
                    return new BatchCutlistSelection(target.FilePath);
                }
                finally { if (File.Exists(temporary)) File.Delete(temporary); }
            }, token);
        }
        throw new AutoBatchDecisionRequiredException(published
            ? "Für die veröffentlichte Cutlist fehlt eine passende lokale Kopie. Bitte die Speicherung im normalen CAN-Ablauf entscheiden oder die Batch-CAN-Speichervorgabe bewusst ändern."
            : "Für diesen Schnittplan ist eine passende gespeicherte Cutlist erforderlich. Bitte die Vorlage im normalen CAN-Ablauf prüfen und geschützt speichern.");
    }
}
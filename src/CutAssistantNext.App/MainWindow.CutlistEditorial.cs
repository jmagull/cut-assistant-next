using System.IO;
using System.Windows;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private string? MainEditableCutlist()
    {
        if (_lastSavedCutlistFilePath is not { } path || _viewModel.AnalysisResult is not { } analysis ||
            _cutPlanViewModel.PendingStart is not null || _cutPlanViewModel.MediaDuration <= TimeSpan.Zero ||
            string.Equals(path, _cutlistWork.ProtectedLocalPath, StringComparison.OrdinalIgnoreCase))
            return null;
        var document = _cutlistWork.SavedDocument ?? _cutlistWork.ImportedDocument;
        if (document is null || analysis.FileSizeBytes is null ||
            analysis.FileSizeBytes != document.General.OriginalFileSizeBytes ||
            !string.Equals(Path.GetFileName(_viewModel.FilePath), document.General.ApplyToFile, StringComparison.OrdinalIgnoreCase) ||
            !CutlistRangeSnapshot.MatchesEditor(document, _cutPlanViewModel))
            return null;
        var range = CutlistRangeSnapshot.Fingerprint(document.Cuts);
        if (_cutlistWork.ForeignOrigin == range && _cutlistWork.ImportedLocalPath is null ||
            _cutlistUploadHistory.ReadForeignOrigin(document) == range) return null;
        return path;
    }

    private void RefreshCutlistEditorialAction()
    {
        if (GenerateCutlistButton is not null)
        {
            var label = MainEditableCutlist() is null ? "Cutlist erzeugen" : "Cutlist bearbeiten";
            if (!Equals(GenerateCutlistButton.Content, label)) GenerateCutlistButton.Content = label;
        }
    }

    private void EditCurrentCutlist(string path)
    {
        var analysis = _viewModel.AnalysisResult!;
        var source = _viewModel.FilePath;
        var context = new CutlistMediaContext(source, analysis, _cutlistMediaGeneration);
        var key = CutlistRangeSnapshot.FromPlan(_cutPlanViewModel.CreateCutPlanSnapshot()).Key;
        EditOwnCutlist(this, CutlistFeedback, path, source, analysis.FileSizeBytes, key, _cutlistWork.ProtectedLocalPath,
            () => IsCurrentCutlistContext(context) && string.Equals(MainEditableCutlist(), path, StringComparison.OrdinalIgnoreCase));
    }

    private bool EditBatchCutlist(BatchCutRow row, Window owner, CutlistFeedbackBanner feedback)
    {
        if (row.EditableCutlistPath is not { } path || row.Job.EditorSnapshot is not { } snapshot) return false;
        var source = row.Job.Request.OriginalFilePath;
        var key = CutlistRangeSnapshot.Fingerprint(row.Job.Request.KeepSegments.Select(keep =>
            new CutlistKeepSegment(keep.Start, keep.Duration)).ToArray());
        return EditOwnCutlist(owner, feedback, path, source, snapshot.Source.Length, key, snapshot.Work.ProtectedLocalPath,
            () => { snapshot.Source.Verify(source); return !_shutdownStarted; });
    }

    private void RefreshEditorialPublication(string source, string path, BatchSourceIdentity identity, string range,
        CutlistDocument original, CutlistDocument document)
    {
        BatchCutlistUpload? upload = null;
        var uploaded = false;
        try
        {
            var url = new CutlistServerSettingsStore().Load()?.PersonalServerUrl;
            if (CutlistServerSettingsValidator.TryValidatePersonalServerUrl(url, out _) &&
                _cutlistUploadHistory.IsOwn(document) && _cutlistUploadHistory.ReadForeignOrigin(document) != range)
            {
                var scope = CutlistUploadHistory.ServerScope(url!);
                _cutlistUploadHistory.RegisterLegacyRevision(document, scope, original);
                var version = _cutlistUploadHistory.CreateUpload(path, document, scope, original);
                _cutlistUploadHistory.RememberPriorPublication(version);
                uploaded = _cutlistUploadHistory.WasUploaded(version);
                upload = uploaded ? null : version;
            }
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            System.Diagnostics.Trace.TraceWarning("Cutlist-Uploadstand konnte nicht aktualisiert werden: {0}", error.GetType().Name);
        }
        // Never leave an old, uploadable snapshot attached after editing that file.
        _batchCutWindow?.RefreshSavedCutlist(source, identity, range, upload, uploaded, path, editorial: true);
    }

    private bool EditOwnCutlist(Window owner, CutlistFeedbackBanner feedback, string path, string source,
        long? size, string key, string? protectedPath, Func<bool> isCurrent)
    {
        var operation = feedback.BeginOperation();
        try
        {
            if (_cutlistUploadInProgress || _batchCutWindow is { IsUploadInProgress: true })
                throw new InvalidOperationException("Bitte warte, bis der laufende Cutlist-Upload beendet ist.");
            if (!isCurrent()) return false;
            var identity = BatchSourceIdentity.Read(source);
            if (identity.Length != size) throw new IOException("Die Originalaufnahme hat sich geändert. Bitte erneut laden.");
            var settings = new CutlistSettingsStore().Load() ?? CutlistSettings.CreateDefault();
            var session = CutlistEditorialSession.Open(path, source, size, key, protectedPath,
                _cutlistUploadHistory, settings, new VideoFolderSettingsStore().Load().OwnCutlistsDirectory);
            var viewModel = CutlistGenerationViewModel.ForEditing(settings, new NamingSettingsLoader().Load(), session.Document);
            var dialog = new CutlistGenerationDialog(viewModel) { Owner = owner };
            dialog.PrepareForEdit();
            var saved = false;
            dialog.SaveRequested += (_, _) =>
            {
                try
                {
                    if (!isCurrent()) throw new IOException("Der Schnittstand ist nicht mehr aktuell.");
                    identity.Verify(source);
                    var document = session.Save(viewModel.EditedInfo());
                    saved = true;
                    if (string.Equals(_viewModel.FilePath, source, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(MainEditableCutlist(), path, StringComparison.OrdinalIgnoreCase))
                    {
                        _cutlistWork.EditorialSaved(_cutPlanViewModel.CreateCutPlanSnapshot(), document);
                        _loadedCutlistAuthor = document.Info.Author;
                        if (_cutNamingState is not null && !string.IsNullOrWhiteSpace(document.Info.SuggestedMovieName))
                            _cutNamingState = _cutNamingState.UseConfirmedMovieName(document.Info.SuggestedMovieName, preserve: true);
                        RefreshCutlistEditorialAction();
                    }
                    // Refresh only publication metadata, never revision/approval or the output file.
                    RefreshEditorialPublication(source, path, identity, key, session.Document, document);
                    dialog.Close();
                    feedback.ShowSaved(operation, path);
                }
                catch (Exception error)
                {
                    MessageBox.Show(dialog, error.Message, "Cutlist bearbeiten", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            dialog.ShowDialog();
            return saved;
        }
        catch (Exception error)
        {
            MessageBox.Show(owner, error.Message, "Cutlist bearbeiten", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }
}
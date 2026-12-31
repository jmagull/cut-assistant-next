using System.IO;
using System.Windows;
using Microsoft.Win32;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private CutlistEditorialTarget? MainEditableCutlist()
    {
        if (_viewModel.AnalysisResult is not { } analysis || _cutPlanViewModel.MediaDuration is not { } duration || duration <= TimeSpan.Zero)
            return null;
        return CutlistEditorialTarget.Find(_cutlistWork, _lastSavedCutlistFilePath, _viewModel.FilePath,
            analysis.FileSizeBytes, _cutlistUploadHistory);
    }

    private void RefreshCutlistEditorialAction()
    {
        if (GenerateCutlistButton is not null)
        {
            var label = MainEditableCutlist() is null ? "Cutlist erzeugen" : "Cutlist bearbeiten";
            if (!Equals(GenerateCutlistButton.Content, label)) GenerateCutlistButton.Content = label;
        }
    }

    private string? EditCurrentCutlist(Window owner, CutlistEditorialTarget target, CutPlan plan)
    {
        var analysis = _viewModel.AnalysisResult!;
        var source = _viewModel.FilePath;
        var context = new CutlistMediaContext(source, analysis, _cutlistMediaGeneration);
        var oldKey = CutlistRangeSnapshot.Fingerprint(target.Document.Cuts);
        var newKey = CutlistRangeSnapshot.FromPlan(plan).Key;
        return EditOwnCutlist(owner, CutlistFeedback, target.LocalPath, source, analysis.FileSizeBytes,
            oldKey, _cutlistWork.ProtectedLocalPath,
            () => IsCurrentCutlistContext(context) && target == MainEditableCutlist() &&
                _cutPlanViewModel.PendingStart is null && CutlistRangeSnapshot.FromPlan(_cutPlanViewModel.CreateCutPlanSnapshot()).Key == newKey,
            target, plan);
    }

    private bool EditBatchCutlist(BatchCutRow row, Window owner, CutlistFeedbackBanner feedback)
    {
        if (row.EditableCutlistPath is not { } path || row.Job.EditorSnapshot is not { } snapshot) return false;
        var source = row.Job.Request.OriginalFilePath;
        var key = CutlistRangeSnapshot.Fingerprint(row.Job.Request.KeepSegments.Select(keep =>
            new CutlistKeepSegment(keep.Start, keep.Duration)).ToArray());
        return EditOwnCutlist(owner, feedback, path, source, snapshot.Source.Length, key, snapshot.Work.ProtectedLocalPath,
            () => { snapshot.Source.Verify(source); return !_shutdownStarted; }) is not null;
    }

    private void RefreshEditorialPublication(string source, string path, BatchSourceIdentity identity, string range,
        CutlistDocument original, CutlistDocument document, bool editorial)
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
        _batchCutWindow?.RefreshSavedCutlist(source, identity, range, upload, uploaded, path, editorial);
    }

    private string? EditOwnCutlist(Window owner, CutlistFeedbackBanner feedback, string? path, string source,
        long? size, string key, string? protectedPath, Func<bool> isCurrent,
        CutlistEditorialTarget? target = null, CutPlan? plan = null)
    {
        var operation = feedback.BeginOperation();
        try
        {
            if (_cutlistUploadInProgress || _batchCutWindow is { IsUploadInProgress: true })
                throw new InvalidOperationException("Bitte warte, bis der laufende Cutlist-Upload beendet ist.");
            if (!isCurrent()) return null;
            var identity = BatchSourceIdentity.Read(source);
            if (identity.Length != size) throw new IOException("Die Originalaufnahme hat sich geändert. Bitte erneut laden.");
            var settings = new CutlistSettingsStore().Load() ?? CutlistSettings.CreateDefault();
            var ownDirectory = new VideoFolderSettingsStore().Load().OwnCutlistsDirectory;
            var session = path is null ? null : CutlistEditorialSession.Open(path, source, size, key, protectedPath,
                _cutlistUploadHistory, settings, ownDirectory);
            var original = session?.Document ?? target?.Document ?? throw new InvalidDataException("Die eigene Cutlist fehlt.");
            if (target is not null && CutlistUploadHistory.Fingerprint(target.Document) != CutlistUploadHistory.Fingerprint(original))
                throw new IOException("Die Cutlist wurde seit dem Laden verändert. Bitte erneut laden.");
            var cuts = plan is null ? null : CutlistKeepSegmentBuilder.Build(plan);
            var newKey = cuts is null ? key : CutlistRangeSnapshot.Fingerprint(cuts);
            var rangesChanged = key != newKey;
            var viewModel = CutlistGenerationViewModel.ForEditing(settings, new NamingSettingsLoader().Load(), original);
            var dialog = new CutlistGenerationDialog(viewModel) { Owner = owner };
            dialog.PrepareForEdit(rangesChanged, serverCopy: session is null);
            string? saved = null;
            dialog.SaveRequested += (_, _) => Save(saveAs: false);
            dialog.SaveAsRequested += (_, _) => Save(saveAs: true);
            dialog.ShowDialog();
            return saved;

            void Save(bool saveAs)
            {
                try
                {
                    if (saved is not null) return;
                    if (!isCurrent()) throw new IOException("Der Schnittstand ist nicht mehr aktuell.");
                    identity.Verify(source);
                    var destination = session;
                    if (destination is null)
                    {
                        string localPath;
                        if (saveAs)
                        {
                            var picker = new SaveFileDialog { Title = "Cutlist speichern unter",
                                Filter = "Cutlist-Dateien (*.cutlist)|*.cutlist", DefaultExt = ".cutlist", AddExtension = true,
                                OverwritePrompt = false, InitialDirectory = ownDirectory, FileName = CutlistFileName.FromOriginal(Path.GetFileName(source)) };
                            if (picker.ShowDialog(dialog) != true) return;
                            localPath = picker.FileName;
                        }
                        else localPath = CutlistOutputTargetResolver.Resolve(ownDirectory, Path.GetFileName(source)).FilePath;
                        destination = CutlistEditorialSession.OpenServerCopy(localPath, source, size,
                            target!.ServerBytes!, _cutlistUploadHistory);
                    }
                    if (!destination.CreatesNewFile && rangesChanged && MessageBox.Show(dialog,
                        $"Die Cutlist existiert bereits:\n{destination.Path}\n\nMöchtest Du diese Cutlist überschreiben?",
                        "Cutlist überschreiben", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
                        return;
                    if (!isCurrent()) throw new IOException("Der Schnittstand ist nicht mehr aktuell.");
                    identity.Verify(source);
                    var mainTarget = MainEditableCutlist();
                    var document = destination.Save(viewModel.EditedInfo(), cuts,
                        claimEditedLegacy: plan is not null && _cutlistWork.CanClaimOwn(plan));
                    saved = destination.Path;
                    if (string.Equals(_viewModel.FilePath, source, StringComparison.OrdinalIgnoreCase) &&
                        (target is not null && mainTarget == target ||
                         target is null && mainTarget is not null && string.Equals(mainTarget.LocalPath, path, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (plan is not null && (rangesChanged || session is null))
                        {
                            _cutlistWork.Saved(plan, document);
                            _lastSavedCutlistFilePath = saved;
                        }
                        else
                            _cutlistWork.EditorialSaved(CutlistCutPlanBuilder.Build(document, _cutPlanViewModel.MediaDuration!.Value), document);
                        _loadedCutlistAuthor = document.Info.Author;
                        if (_cutNamingState is not null && !string.IsNullOrWhiteSpace(document.Info.SuggestedMovieName))
                            _cutNamingState = _cutNamingState.UseConfirmedMovieName(document.Info.SuggestedMovieName, preserve: true);
                        RefreshCutlistEditorialAction();
                    }
                    // A revised plan is not the plan of the previous video output. Its old
                    // upload must not masquerade as an upload of the newly saved Cutlist.
                    if (rangesChanged && !destination.CreatesNewFile)
                        _batchCutWindow?.InvalidateReplacedCutlist(source, identity, newKey, saved);
                    RefreshEditorialPublication(source, saved, identity, newKey, original, document,
                        editorial: !rangesChanged && !destination.CreatesNewFile);
                    dialog.Close();
                    feedback.ShowSaved(operation, saved);
                }
                catch (Exception error)
                {
                    MessageBox.Show(dialog, error.Message, "Cutlist bearbeiten", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch (Exception error)
        {
            MessageBox.Show(owner, error.Message, "Cutlist bearbeiten", MessageBoxButton.OK, MessageBoxImage.Error);
            return null;
        }
    }
}

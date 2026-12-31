using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.State;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;
using CutAssistantNext.Media.Cutting;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private BatchCutWindow? _batchCutWindow;
    private BatchCutJob? _batchEditorJob;
    private bool _batchEditorUsesOriginalCutlist;
    private readonly CutlistUploadHistory _cutlistUploadHistory = new();

    private void BatchCutMenuItem_Click(object sender, RoutedEventArgs e) => ShowBatchCutWindow();

    internal bool ConfirmBatchDeparture(Func<bool>? confirm = null) => (_autoBatchSelectionWindow is not { HasActivePreparation: true } && _batchCutWindow is not { HasOpenJobs: true }) ||
        (confirm?.Invoke() ?? (new BatchExitDialog { Owner = this }).ShowDialog() == true);

    private BatchCutWindow GetBatchCutWindow()
    {
        if (_batchCutWindow is not null) return _batchCutWindow;
        var window = new BatchCutWindow(() =>
            !_shutdownStarted && !_cutOutputOpening && !_audioTrackCopyInProgress && !_joinInProgress,
            _cutReviewController.ReviewAsync, SendBatchCutlistAsync, _cutlistUploadHistory.WasUploaded,
            RateBatchCutlistAsync, CaptureBatchEngines, revise: OpenBatchRevisionAsync,
            endRevision: ConfirmEndBatchRevision, completeRevision: CompleteBatchEditorRevision,
            ratingAvailable: context => _cutlistRatings.IsAvailableAsync(context), editCutlist: EditBatchCutlist) { Owner = this };
        window.CancelRequested += () => _autoBatchSelectionWindow?.CancelPreparation();
        window.RunningStatusChanged += MainBatchBanner.UpdateStatus;
        window.CompletionChanged += MainBatchBanner.UpdateCompletion;
        MainBatchBanner.OpenBatchRequested += ShowBatchCutWindow;
        MainBatchBanner.CompletionDismissed += window.DismissCompletionNotice;
        return _batchCutWindow = window;
    }

    private void ShowBatchCutWindow()
    {
        if (_shutdownStarted) return;
        var window = GetBatchCutWindow();
        if (!window.IsVisible) window.Show();
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
    }

    private async Task<bool> EnqueueBatchCutAsync(CutOutputDialog dialog, MediaAnalysisResult analysis,
        CutEngineKind engineKind, CutNamingState namingDraft)
    {
        var source = _viewModel.FilePath;
        var context = new CutlistMediaContext(source, analysis, _cutlistMediaGeneration);
        if (!dialog.IsVisible || !IsCurrentCutlistContext(context)) return false;
        var plan = CutlistSaveGuard.CreateSnapshot(_cutPlanViewModel);
        var stand = CutlistRangeSnapshot.FromPlan(plan);
        var mode = _cutPlanViewModel.IsKeepMode ? CutEditingMode.Keep : CutEditingMode.Remove;
        var framesPerSecond = CutMediaAnalysisValidator.GetFramesPerSecond(analysis);
        var decision = GetBatchPreparationDecision(engineKind, analysis, plan);
        var revision = _batchEditorJob;
        var prepareVideo = engineKind != CutEngineKind.Mp4Box &&
            ConfiguredCutEngineFactory.RequiresPreparation(engineKind, analysis) &&
            !VideoPreparation.ConvertsMp3(engineKind, analysis);
        if (prepareVideo)
        {
            if (MessageBox.Show(dialog, VideoPreparation.ConfirmationText(engineKind, analysis),
                "Verlustfreie Video-Vorbereitung", MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) != MessageBoxResult.Yes || !CanQueueCurrentCut()) return false;
            decision = null;
        }

        var preparation = await Task.Run(() =>
        {
            var folders = new VideoFolderSettingsStore().Load();
            var target = MovieOutputTargetResolver.Resolve(folders.CutVideosDirectory,
                namingDraft.OutputMovieName ?? namingDraft.SuggestedMovieName, source, allowBlockedTarget: true);
            return (target.FilePath, WorkingDirectory: folders.ResolveWorkingDirectory(target.FilePath),
                target.Exists,
                TempAtOutput: folders.WorkingDirectoryMode == CutWorkingDirectoryMode.OutputDirectory,
                folders.OwnCutlistsDirectory, SourceIdentity: BatchSourceIdentity.Read(source));
        });
        if (!CanQueueCurrentCut()) return false;
        if (analysis.FileSizeBytes is { } analyzedSize && preparation.SourceIdentity.Length != analyzedSize)
            throw new IOException("Die Originalaufnahme hat sich seit der Medienanalyse geändert.");
        if (revision is not null && (preparation.Exists ||
            string.Equals(preparation.FilePath, revision.Request.OutputFilePath, StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Bitte für die Überarbeitung einen freien Ausgabenamen wählen. Der bisherige Film bleibt erhalten.");

        var request = CutRequestFactory.Create(source, preparation.FilePath, plan, framesPerSecond)
            .WithWorkingDirectory(preparation.WorkingDirectory);
        var namingBeforeQueue = _cutNamingState;
        var fromServer = _cutlistWork.CanUseServerSnapshot(plan);
        var importedDocument = _cutlistWork.ImportedDocument;
        var savedDocument = _cutlistWork.SavedDocument;
        var publication = await Task.Run(() =>
        {
            var url = new CutlistServerSettingsStore().Load()?.PersonalServerUrl;
            var scope = CutlistServerSettingsValidator.TryValidatePersonalServerUrl(url, out _)
                ? CutlistUploadHistory.ServerScope(url!) : null;
            var uploaded = _cutlistUploadHistory.HasPublishedRanges(
                source, analysis.FileSizeBytes, stand.Key, scope, importedDocument, savedDocument);
            return (Scope: scope, Published: fromServer || uploaded, Uploaded: uploaded,
                PublishedDefault: new CutlistSettingsStore().Load()?.PublishedBatchStorage ?? BatchPublishedStoragePreference.Ask);
        });
        if (!CanQueueCurrentCut()) return false;
        var storage = BatchCutlistRequirement.DetermineStorage(publication.Published, _cutlistWork.IsEditedExisting(stand));
        var selection = await BatchCutlistRequirement.PrepareAsync(source, analysis.FileSizeBytes, plan,
            _lastSavedCutlistFilePath, preparation.OwnCutlistsDirectory, _cutlistWork.ImportedLocalPath, storage,
            mode =>
            {
                var prompt = new BatchCutlistStorageDialog(mode) { Owner = dialog };
                return prompt.ShowDialog() == true ? prompt.Choice : BatchCutlistChoice.Cancel;
            },
            () => ShowCutlistSaveDialog(dialog, analysis, plan, engineKind, namingDraft), CanQueueCurrentCut,
            publication.PublishedDefault);
        if (selection is null || !CanQueueCurrentCut()) return false;
        var savedCutlist = selection.LocalPath;
        var canClaimOwn = _cutlistWork.CanClaimOwn(plan);
        var cutlistUpload = await Task.Run(() => CaptureBatchUpload(savedCutlist, source, analysis.FileSizeBytes,
            plan, canClaimOwn, publication.Scope, importedDocument, savedDocument));
        if (!CanQueueCurrentCut()) return false;

        var rating = _cutlistRatings.Current ?? (_batchEditorUsesOriginalCutlist ? revision?.CutlistRating : null);
        if (rating is not null && !StringComparer.OrdinalIgnoreCase.Equals(rating.MediaPath, source))
            rating = null;
        var ratingHistoryKey = rating?.Source.Key;
        var alreadyRated = false;
        if (rating is not null && !await _cutlistRatings.IsAvailableAsync(rating))
        {
            alreadyRated = await _cutlistRatings.WasAcceptedAsync(rating);
            rating = null;
        }
        await Task.Run(() => preparation.SourceIdentity.VerifyMetadata(source));
        if (!CanQueueCurrentCut()) return false;

        var job = new BatchCutJob(engineKind, request)
        {
            EditingMode = mode, PreparationDecision = decision, PrepareVideo = prepareVideo, UseOutputDirectoryForTemp = preparation.TempAtOutput,
            SavedCutlistPath = savedCutlist,
            DirectCutlistMode = selection.DirectMode,
            OwnCutlistUpload = cutlistUpload.Upload,
            CutlistRating = rating,
            RatingHistoryKey = ratingHistoryKey, CutlistAlreadyRated = alreadyRated,
            CutlistAlreadyUploaded = cutlistUpload.Uploaded ?? publication.Uploaded,
            PreviousJobId = revision?.Id,
            EditorSnapshot = new(preparation.SourceIdentity, plan.MediaDuration, _cutlistWork.Capture(), namingDraft,
                _loadedCutlistAuthor, _loadedIntendedCutApplicationName, publication.Published,
                CutlistImportReview.NeedsTailProbe(CutlistKeepSegmentBuilder.Build(plan),
                    CutlistImportReview.GetVideoEnd(analysis, plan.MediaDuration))),
        };
        GetBatchCutWindow().Enqueue(job, initialDecision:
            preparation.Exists ? BatchCutDecision.OutputExists(request.OutputFilePath) : decision,
            revisionOf: revision?.Id);
        ClearBatchEditorRevision();
        if (ReferenceEquals(_cutNamingState, namingBeforeQueue)) _cutNamingState = namingDraft;
        return true;

        bool CanQueueCurrentCut() => dialog.IsVisible && IsCurrentCutlistContext(context) &&
            ReferenceEquals(revision, _batchEditorJob) && _cutPlanViewModel.PendingStart is null &&
            stand.Matches(_cutPlanViewModel.CreateCutPlanSnapshot());
    }

    private async Task<bool> OpenBatchRevisionAsync(BatchCutJob job)
    {
        if (!CanOpenMedia || _batchEditorJob is not null || job.EditorSnapshot is not { } snapshot) return false;
        var path = job.Request.OriginalFilePath;
        var token = _mediaInputCancellation.Token;
        _mediaLoadInProgress = true;
        try
        {
            StopSecondsJump();
            var plan = await Task.Run(() =>
            {
                snapshot.Source.Verify(path);
                return snapshot.CreatePlan(job.Request);
            }, token);
            var analysis = await _viewModel.ProbeAsync(path, token);
            if (analysis.VideoStreams.Count == 0 || analysis.Duration != snapshot.MediaDuration)
                throw new IOException("Die Originalaufnahme hat nicht mehr die beim Einreihen erfasste Dauer oder Videospur.");
            var savedPath = await BatchCutlistRequirement.FindSavedAsync(path, analysis.FileSizeBytes, plan,
                job.SavedCutlistPath, new VideoFolderSettingsStore().Load().OwnCutlistsDirectory,
                snapshot.Work.ImportedLocalPath);
            await Task.Run(() => snapshot.Source.VerifyMetadata(path), token);
            if (_isClosed || !ConfirmMediaReplacement(
                "Die aktuellen Schnittänderungen wurden noch nicht gespeichert.\n\n" +
                "Möchtest du diese Änderungen verwerfen und den ursprünglichen Schnittstand des Batch-Auftrags wiederherstellen?",
                "Ungesicherte Schnittänderungen")) return false;
            await _cutReviewController.CloseCurrentAsync();
            if (!await LoadMediaFileCoreAsync(path, analysis, job.EditingMode)) return false;

            _cutPlanViewModel.LoadCutPlan(plan);
            _cutlistWork.Restore(snapshot.Work, plan, savedPath is not null || snapshot.Published);
            _lastSavedCutlistFilePath = savedPath;
            RefreshCutlistEditorialAction();
            _loadedCutlistAuthor = snapshot.Author;
            _loadedIntendedCutApplicationName = snapshot.IntendedApplication;
            _cutNamingState = snapshot.Naming.UseOutputMovieName(
                Path.GetFileNameWithoutExtension(job.Request.OutputFilePath) + " (Korrektur)");
            _batchEditorJob = job;
            _batchEditorUsesOriginalCutlist = true;
            RefreshCutlistEditorialAction();
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Activate();
            return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return false; }
        catch (Exception error) { ShowMediaInputError(error); return false; }
        finally { _mediaLoadInProgress = false; }
    }

    private bool ConfirmEndBatchRevision()
    {
        if (!CanOpenMedia || _batchEditorJob is null) return false;
        if (MessageBox.Show((Window?)_batchCutWindow ?? this,
            "Überarbeitung beenden und den bisherigen Film wieder zur Prüfung stellen? Ungesicherte Schnitte bleiben im Hauptfenster und können dort gespeichert werden.",
            "Überarbeitung beenden", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
            return false;
        EndBatchRevision();
        return true;
    }

    private void EndBatchRevision()
    {
        if (_batchEditorJob is { } job) _batchCutWindow?.EndRevision(job.Id);
        ClearBatchEditorRevision();
    }

    private void CompleteBatchEditorRevision(Guid id, UsedCutlistRatingContext? rating)
    {
        if (_batchEditorJob?.Id != id) return;
        ClearBatchEditorRevision();
    }

    private void ClearBatchEditorRevision()
    {
        _batchEditorJob = null;
        _batchEditorUsesOriginalCutlist = false;
    }

    private (BatchCutlistUpload? Upload, bool? Uploaded) CaptureBatchUpload(string? path, string source, long? sourceSize,
        CutPlan plan, bool canClaimOwn, string? scope, params CutlistDocument?[] predecessors)
    {
        if (path is null) return (null, null);
        var document = BatchCutlistRequirement.ReadMatching(path, Path.GetFileName(source), sourceSize, plan)
            ?? throw new IOException("Der aktuelle Schnittstand konnte nicht aus der Cutlist gelesen werden.");
        if (scope is null) return (null, null);
        var version = _cutlistUploadHistory.CreateUpload(path, document, scope, predecessors);
        var uploaded = _cutlistUploadHistory.WasUploaded(version);
        return (canClaimOwn && !uploaded ? _cutlistUploadHistory.CaptureOwn(path, document, scope, predecessors) : null, uploaded);
    }

    private async Task RefreshBatchSavedCutlistAsync(string source, string path, CutlistDocument document,
        CutlistDocument? imported, CutlistDocument? previouslySaved)
    {
        // Optional publication history must not turn a successfully saved cutlist into a failed save.
        try
        {
            var window = _batchCutWindow;
            var update = await Task.Run(() =>
            {
                var url = new CutlistServerSettingsStore().Load()?.PersonalServerUrl;
                if (!CutlistServerSettingsValidator.TryValidatePersonalServerUrl(url, out _) ||
                    CutlistUploadHistory.Fingerprint(CutlistFileReader.Read(path)) != CutlistUploadHistory.Fingerprint(document) ||
                    !_cutlistUploadHistory.IsOwn(document) ||
                    _cutlistUploadHistory.ReadForeignOrigin(document) == CutlistRangeSnapshot.Fingerprint(document.Cuts))
                    return (Identity: (BatchSourceIdentity?)null, Upload: (BatchCutlistUpload?)null, Uploaded: false);
                var scope = CutlistUploadHistory.ServerScope(url!);
                _cutlistUploadHistory.RegisterLegacyRevision(document, scope, previouslySaved, imported);
                var version = _cutlistUploadHistory.CreateUpload(path, document, scope, imported, previouslySaved);
                _cutlistUploadHistory.RememberPriorPublication(version);
                if (window is null) return (Identity: (BatchSourceIdentity?)null, Upload: (BatchCutlistUpload?)null, Uploaded: false);
                var identity = BatchSourceIdentity.Read(source);
                if (document.General.OriginalFileSizeBytes != identity.Length ||
                    !StringComparer.OrdinalIgnoreCase.Equals(Path.GetFileName(source), document.General.ApplyToFile))
                    return (Identity: (BatchSourceIdentity?)null, Upload: (BatchCutlistUpload?)null, Uploaded: false);
                var uploaded = _cutlistUploadHistory.WasUploaded(version);
                return (Identity: (BatchSourceIdentity?)identity, Upload: uploaded ? null : version, Uploaded: uploaded);
            });
            if (!_isClosed && !_shutdownStarted && ReferenceEquals(window, _batchCutWindow) && update.Identity is { } identity)
                window?.RefreshSavedCutlist(source, identity, CutlistRangeSnapshot.Fingerprint(document.Cuts), update.Upload, update.Uploaded, path);
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            System.Diagnostics.Trace.TraceWarning("Optionaler Batch-Cutlist-Stand konnte nicht aktualisiert werden: {0}", error.GetType().Name);
        }
    }

    private async Task RecordSingleBatchCorrectionAsync(BatchCutJob previous, CutRequest request, CutPlan plan,
        CutCompletionViewModel completion, MediaAnalysisResult analysis, CutEngineKind engine, string protocol)
    {
        var result = completion.Result;
        var original = previous.EditorSnapshot!;
        var fromServer = _cutlistWork.CanUseServerSnapshot(plan);
        var canClaimOwn = _cutlistWork.CanClaimOwn(plan);
        var lastSaved = _lastSavedCutlistFilePath;
        var work = _cutlistWork.Capture();
        var source = request.OriginalFilePath;
        var mode = _cutPlanViewModel.EditingMode;
        var naming = (_cutNamingState ?? original.Naming).UseOutputMovieName(Path.GetFileName(result.OutputFilePath));
        var author = _loadedCutlistAuthor;
        var intended = _loadedIntendedCutApplicationName;
        var rating = _cutlistRatings.Current ?? (_batchEditorUsesOriginalCutlist ? previous.CutlistRating : null);
        var motor = engine.DisplayName();
        var note = $"Korrektur im Einzelschnitt mit {motor}: {result.OutputFilePath}\n{protocol}";
        try
        {
            var stored = await Task.Run(async () =>
            {
                var identity = BatchSourceIdentity.Read(result.OutputFilePath);
                var folders = new VideoFolderSettingsStore().Load();
                var path = await BatchCutlistRequirement.FindSavedAsync(source, analysis.FileSizeBytes, plan,
                    lastSaved, folders.OwnCutlistsDirectory, work.ImportedLocalPath);
                var url = new CutlistServerSettingsStore().Load()?.PersonalServerUrl;
                var scope = CutlistServerSettingsValidator.TryValidatePersonalServerUrl(url, out _)
                    ? CutlistUploadHistory.ServerScope(url!) : null;
                var uploaded = _cutlistUploadHistory.HasPublishedRanges(source, analysis.FileSizeBytes,
                    CutlistRangeSnapshot.FromPlan(plan).Key, scope, work.ImportedDocument, work.SavedDocument);
                var published = fromServer || uploaded;
                var version = CaptureBatchUpload(path, source, analysis.FileSizeBytes, plan, canClaimOwn, scope,
                    work.ImportedDocument, work.SavedDocument, original.Work.ImportedDocument, original.Work.SavedDocument);
                return (Identity: identity, Path: path, Published: published, version.Upload, Uploaded: version.Uploaded ?? uploaded);
            });
            if (rating is not null && !StringComparer.OrdinalIgnoreCase.Equals(rating.MediaPath, source))
                rating = null;
            var ratingHistoryKey = rating?.Source.Key;
            var alreadyRated = false;
            if (rating is not null && !await _cutlistRatings.IsAvailableAsync(rating))
            {
                alreadyRated = await _cutlistRatings.WasAcceptedAsync(rating);
                rating = null;
            }
            if (_isClosed || !ReferenceEquals(previous, _batchEditorJob)) return;
            var originalRequest = new CutRequest(source, result.OutputFilePath, request.KeepSegments,
                request.FramesPerSecond, workingDirectory: request.WorkingDirectory);
            var job = new BatchCutJob(engine, originalRequest)
            {
                PreviousJobId = previous.Id, EditingMode = mode, SavedCutlistPath = stored.Path,
                DirectCutlistMode = stored.Path is not null ? null : stored.Published
                    ? BatchCutlistStorage.Published : BatchCutlistStorage.Modified,
                OwnCutlistUpload = stored.Upload, CutlistRating = rating,
                RatingHistoryKey = ratingHistoryKey, CutlistAlreadyRated = alreadyRated, CutlistAlreadyUploaded = stored.Uploaded,
                EditorSnapshot = new(original.Source, plan.MediaDuration, work, naming, author, intended,
                    stored.Published, CutlistImportReview.NeedsTailProbe(CutlistKeepSegmentBuilder.Build(plan),
                        CutlistImportReview.GetVideoEnd(analysis, plan.MediaDuration))),
            };
            _batchCutWindow?.RecordSingleAttempt(previous.Id, note,
                new(job, result, stored.Identity, completion.ReviewIdentity, completion));
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            _batchCutWindow?.RecordSingleAttempt(previous.Id, note + "\nDer Stand konnte nicht zur Batch-Freigabe vorbereitet werden: " + error.Message);
        }
    }

    private async Task<bool> RateBatchCutlistAsync(UsedCutlistRatingContext context)
    {
        if (!await _cutlistRatings.IsPendingAsync(context)) return false;
        var sent = await (RatingEditor ?? (item => ShowRatingEditorAsync(item, (Window?)_batchCutWindow ?? this)))(context);
        await RefreshRatingActionAsync();
        return sent;
    }

    private async Task<CutlistUploadResult> SendBatchCutlistAsync(BatchCutlistUpload upload)
    {
        if (_cutlistUploadInProgress)
            throw new InvalidOperationException("Es läuft bereits ein Cutlist-Upload.");
        var settings = new CutlistServerSettingsStore().Load();
        if (string.IsNullOrWhiteSpace(settings?.PersonalServerUrl))
            throw new InvalidOperationException("Bitte zuerst unter Cutlist-Einstellungen die persönliche Server-URL eintragen.");
        if (!CutlistServerSettingsValidator.TryValidatePersonalServerUrl(settings.PersonalServerUrl, out var error))
            throw new InvalidOperationException(error);
        if (upload.ServerScope is { } scope && scope != CutlistUploadHistory.ServerScope(settings.PersonalServerUrl))
            throw new InvalidOperationException("Das Serverkonto wurde seit dem Einreihen geändert. Bei Bedarf neu einreihen.");

        using var gate = _cutlistUploadHistory.AcquireUploadLock(upload.RangeFingerprint ?? upload.Fingerprint);
        if (_cutlistUploadHistory.WasUploaded(upload))
            throw new InvalidOperationException("Diese Cutlist ist bereits als hochgeladen erfasst.");
        _cutlistUploadInProgress = true;
        try
        {
            var result = await SendCutlistToServerAsync(settings.PersonalServerUrl, upload.FileName, upload.Payload);
            _cutlistUploadHistory.RememberUploaded(upload);
            _cutlistUploadHistory.RememberOwnServerPublication(upload, settings.PersonalServerUrl, result.CutlistId);
            return result;
        }
        finally { _cutlistUploadInProgress = false; }
    }

    internal static BatchCutDecision? GetBatchPreparationDecision(CutEngineKind kind, MediaAnalysisResult analysis, CutPlan plan)
    {
        if (ConfiguredCutEngineFactory.RequiresPreparation(kind, analysis) || VideoPreparation.ConvertsMp3(kind, analysis))
            return new("Nicht für den Batch-Betrieb geeignet\n\n" +
                "Dieser Film benötigt eine bestätigungspflichtige Video- oder Tonvorbereitung.\n" +
                "CAN stellt den Auftrag zur Sicherheit zurück. Es liegt kein Programmfehler vor.",
                ["Bitte den Film im normalen CAN-Einzelschnitt selbst schneiden."]);
        if (kind == CutEngineKind.Mp4Box &&
            CutlistImportReview.NeedsTailProbe(CutlistKeepSegmentBuilder.Build(plan), CutlistImportReview.GetVideoEnd(analysis, plan.MediaDuration)))
            return new("Der letzte Behaltebereich beginnt sehr nah am Videoende und muss vor MP4Box geprüft werden.",
                [Mp4BoxTailInstruction]);
        return null;
    }

    private Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine> CaptureBatchEngines()
    {
        var otrCan = new OtrCanSettingsStore().Load();
        var resolver = new ToolPathResolver();
        var current = new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
        var ffmpeg = new FfmpegSettings
        {
            FfprobeExecutablePath = ResolveForBatch(BundledToolKind.Ffprobe, current.FfprobeExecutablePath),
            FfmpegExecutablePath = ResolveForBatch(BundledToolKind.Ffmpeg, current.FfmpegExecutablePath),
        };
        var mp4Box = new CutApplicationSettings
        {
            ExecutablePath = ResolveForBatch(BundledToolKind.Mp4Box, new CutApplicationSettingsStore().Load()?.ExecutablePath),
        };
        var factory = new ConfiguredMp4BoxCutServiceFactory(() => mp4Box,
            (path, reporter) => new Mp4BoxRunner(path, _logger, reporter));
        var checks = new ToolFunctionChecks();
        return (job, progress) =>
        {
            if (job.FrameTimeConsent is { Available: true } consent)
            {
                if (job.Engine != CutEngineKind.Mp4Box) throw new InvalidOperationException("Ungültiger Bildzeit-Fallback-Auftrag.");
                return new ConfirmedFrameTimeEngine(new ConfiguredCutEngineFactory(factory, ffmpegSettings: ffmpeg)
                    .CreateFrameTimeFallback(), consent.Failure.Evidence);
            }
            if (job.UseMp4BoxFallback)
            {
                progress.Report(new(CutProgressKind.Output, $"Bestätigter Motorwechsel zu MP4Box: {mp4Box.ExecutablePath}"));
                return new ConfiguredCutEngineFactory(factory, ffmpegSettings: ffmpeg).CreateConfirmedMp4BoxFallback();
            }
            if (job.Engine == CutEngineKind.Mp4Box)
            {
                progress.Report(new(CutProgressKind.Output, $"MP4Box: {mp4Box.ExecutablePath}\nffprobe: {ffmpeg.FfprobeExecutablePath}"));
                return factory.Create(progress, new ConfiguredCutOutputAnalyzer(ffmpeg), async token =>
                {
                    progress.Report(new(CutProgressKind.Status, "MP4Box und ffprobe werden geprüft …"));
                    var result = await checks.CheckMp4BoxAsync(mp4Box.ExecutablePath, ffmpeg, false, token).ConfigureAwait(false);
                    progress.Report(new(CutProgressKind.Output, result.Message));
                    if (!result.Compatible) throw new InvalidOperationException(result.Message);
                });
            }

            var motor = AudioDevelopmentEngine.Resolve(otrCan, AppContext.BaseDirectory);
            progress.Report(new(CutProgressKind.Output,
                $"{job.Engine.DisplayName()}: {motor.ExecutablePath}\nffmsindex: {otrCan.FfmsIndexExecutablePath}\n" +
                $"FFmpeg: {ffmpeg.FfmpegExecutablePath}\nffprobe: {ffmpeg.FfprobeExecutablePath}"));
            var configured = new ConfiguredCutEngineFactory(factory,
                chooseAudioRecovery: (offer, token) => BatchCutDecision.ChooseAudioRecoveryAsync(job,
                    job.EditorSnapshot?.RequiresMp4BoxTailCheck == true
                        ? offer with { Mp4BoxAvailable = false, Mp4BoxReason = offer.Mp4BoxAvailable
                            ? Mp4BoxTailInstruction : offer.Mp4BoxReason + " " + Mp4BoxTailInstruction }
                        : offer, token),
                ffmpegSettings: ffmpeg, captureBatchEvidence: true);
            var normal = configured.Create(job.Engine, otrCan, progress);
            if (job.PrepareVideo) normal = configured.PrepareConfirmedBatchVideo(normal, job.Engine);
            return new FrameTimeDecisionEngine(normal, configured.CreateFrameTimeFallback(),
                (offer, token) => BatchCutDecision.ChooseFrameTimeAsync(
                    job.EditorSnapshot?.RequiresMp4BoxTailCheck == true
                        ? offer with { Available = false, Reason = Mp4BoxTailInstruction }
                        : offer, token));
        };

        string ResolveForBatch(BundledToolKind tool, string? path) =>
            resolver.TryResolve(tool, path) ?? resolver.GetBundledPath(tool);
    }

    private const string Mp4BoxTailInstruction = "Ein sehr kurzer letzter Behaltebereich kann ohne nutzbares Bild enden. " +
        "MP4Box im Einzelschnitt mit Endbereichsprüfung verwenden oder die Schnittgrenzen im Hauptfenster korrigieren und neu einreihen.";
}

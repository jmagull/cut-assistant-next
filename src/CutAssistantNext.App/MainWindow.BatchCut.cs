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
using CutAssistantNext.Media.Cutting;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private BatchCutWindow? _batchCutWindow;
    private readonly CutlistUploadHistory _cutlistUploadHistory = new();

    private void BatchCutMenuItem_Click(object sender, RoutedEventArgs e) => ShowBatchCutWindow();

    internal bool ConfirmBatchDeparture(Func<bool>? confirm = null) => _batchCutWindow is not { HasOpenJobs: true } ||
        (confirm?.Invoke() ?? (new BatchExitDialog { Owner = this }).ShowDialog() == true);

    private BatchCutWindow GetBatchCutWindow()
    {
        if (_batchCutWindow is not null) return _batchCutWindow;
        var window = new BatchCutWindow(() =>
            !_shutdownStarted && !_cutOutputOpening && !_audioTrackCopyInProgress && !_joinInProgress,
            _cutReviewController.ReviewAsync, SendBatchCutlistAsync, _cutlistUploadHistory.WasUploaded,
            RateBatchCutlistAsync, CaptureBatchEngines) { Owner = this };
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
        if (!CanQueueCurrentCut()) return false;
        var plan = CutlistSaveGuard.CreateSnapshot(_cutPlanViewModel);
        var mode = _cutPlanViewModel.IsKeepMode ? CutEditingMode.Keep : CutEditingMode.Remove;
        var framesPerSecond = CutMediaAnalysisValidator.GetFramesPerSecond(analysis);
        var decision = GetBatchPreparationDecision(engineKind, analysis, plan);

        var preparation = await Task.Run(() =>
        {
            var folders = new VideoFolderSettingsStore().Load();
            var target = MovieOutputTargetResolver.Resolve(folders.CutVideosDirectory,
                namingDraft.OutputMovieName ?? namingDraft.SuggestedMovieName, source, allowBlockedTarget: true);
            return (target.FilePath, WorkingDirectory: folders.ResolveWorkingDirectory(target.FilePath),
                target.Exists,
                TempAtOutput: folders.WorkingDirectoryMode == CutWorkingDirectoryMode.OutputDirectory, folders.OwnCutlistsDirectory);
        });
        if (!CanQueueCurrentCut()) return false;

        var request = CutRequestFactory.Create(source, preparation.FilePath, plan, framesPerSecond)
            .WithWorkingDirectory(preparation.WorkingDirectory);
        var namingBeforeQueue = _cutNamingState;
        var savedCutlist = await BatchCutlistRequirement.EnsureSavedAsync(source, analysis.FileSizeBytes, plan,
            _lastSavedCutlistFilePath, preparation.OwnCutlistsDirectory,
            () => CanQueueCurrentCut() ? ShowCutlistSaveDialog(dialog, analysis, plan, engineKind, namingDraft) : null);
        if (savedCutlist is null || !CanQueueCurrentCut()) return false;
        var ownUpload = await Task.Run(() =>
            BatchCutlistRequirement.ReadMatching(savedCutlist, Path.GetFileName(source), analysis.FileSizeBytes, plan) is { } document
                ? _cutlistUploadHistory.CaptureOwn(savedCutlist, document) : null);
        if (!CanQueueCurrentCut()) return false;

        var rating = _cutlistRatings.Current;
        if (rating is not null && (!StringComparer.OrdinalIgnoreCase.Equals(rating.MediaPath, source) ||
            !await _cutlistRatings.IsPendingAsync(rating)))
            rating = null;
        if (!CanQueueCurrentCut()) return false;

        var job = new BatchCutJob(engineKind, request)
        {
            EditingMode = mode, PreparationDecision = decision, UseOutputDirectoryForTemp = preparation.TempAtOutput,
            SavedCutlistPath = savedCutlist,
            OwnCutlistUpload = ownUpload,
            CutlistRating = rating,
        };
        GetBatchCutWindow().Enqueue(job, initialDecision:
            preparation.Exists ? BatchCutDecision.OutputExists(request.OutputFilePath) : decision);
        if (rating is not null && ReferenceEquals(_cutlistRatings.Current, rating)) _cutlistRatings.Clear();
        if (ReferenceEquals(_cutNamingState, namingBeforeQueue)) _cutNamingState = namingDraft;
        return true;

        bool CanQueueCurrentCut() => dialog.IsVisible && !_shutdownStarted &&
            ReferenceEquals(analysis, _viewModel.AnalysisResult) && StringComparer.OrdinalIgnoreCase.Equals(source, _viewModel.FilePath);
    }

    private Task<bool> RateBatchCutlistAsync(UsedCutlistRatingContext context) =>
        _cutlistRatings.CompleteAsync(context, ShowRatingQuestionAsync, ShowRatingEditorAsync);

    private async Task<CutlistUploadResult> SendBatchCutlistAsync(BatchCutlistUpload upload)
    {
        if (_cutlistUploadInProgress)
            throw new InvalidOperationException("Es läuft bereits ein Cutlist-Upload.");
        var settings = new CutlistServerSettingsStore().Load();
        if (string.IsNullOrWhiteSpace(settings?.PersonalServerUrl))
            throw new InvalidOperationException("Bitte zuerst unter Cutlist-Einstellungen die persönliche Server-URL eintragen.");
        if (!CutlistServerSettingsValidator.TryValidatePersonalServerUrl(settings.PersonalServerUrl, out var error))
            throw new InvalidOperationException(error);

        using var gate = _cutlistUploadHistory.AcquireUploadLock(upload.Fingerprint);
        if (_cutlistUploadHistory.WasUploaded(upload.Fingerprint))
            throw new InvalidOperationException("Diese Cutlist ist bereits als hochgeladen erfasst.");
        _cutlistUploadInProgress = true;
        try
        {
            var result = await SendCutlistToServerAsync(settings.PersonalServerUrl, upload.FileName, upload.Payload);
            _cutlistUploadHistory.RememberUploaded(upload.Fingerprint);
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
                ["Die Endbereichsprüfung im MP4Box-Einzelschnitt ausführen oder den Schnittplan korrigieren und neu einreihen."]);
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
                $"otr-can: {motor.ExecutablePath}\nffmsindex: {otrCan.FfmsIndexExecutablePath}\n" +
                $"FFmpeg: {ffmpeg.FfmpegExecutablePath}\nffprobe: {ffmpeg.FfprobeExecutablePath}"));
            var configured = new ConfiguredCutEngineFactory(factory,
                chooseAudioRecovery: (offer, token) => BatchCutDecision.ChooseAudioRecoveryAsync(job, offer, token),
                ffmpegSettings: ffmpeg, captureBatchEvidence: true);
            return configured.Create(job.Engine, otrCan, progress);
        };

        string ResolveForBatch(BundledToolKind tool, string? path) =>
            resolver.TryResolve(tool, path) ?? resolver.GetBundledPath(tool);
    }
}

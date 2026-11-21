using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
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

    private void BatchCutMenuItem_Click(object sender, RoutedEventArgs e) => ShowBatchCutWindow();

    internal bool ConfirmBatchDeparture(Func<bool>? confirm = null) => _batchCutWindow is not { HasOpenJobs: true } ||
        (confirm?.Invoke() ?? (new BatchExitDialog { Owner = this }).ShowDialog() == true);

    private BatchCutWindow GetBatchCutWindow()
    {
        if (_batchCutWindow is not null) return _batchCutWindow;
        var window = new BatchCutWindow(() =>
            !_shutdownStarted && !_cutOutputOpening && !_audioTrackCopyInProgress && !_joinInProgress,
            _cutReviewController.ReviewAsync) { Owner = this };
        window.RunningStatusChanged += MainBatchBanner.UpdateStatus;
        SpotlightWindowPersistence.Attach(window, new WindowSettingsStore(Path.Combine(
            Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!, "batch-window-settings.json")),
            saveOnHide: true);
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
        CutEngineKind engineKind, OtrCanSettings otrCan, string outputName)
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
            var target = MovieOutputTargetResolver.Resolve(folders.CutVideosDirectory, outputName, source, allowBlockedTarget: true);
            return (target.FilePath, WorkingDirectory: folders.ResolveWorkingDirectory(target.FilePath),
                CreateEngine: CaptureBatchEngine(engineKind, otrCan), target.Exists,
                TempAtOutput: folders.WorkingDirectoryMode == CutWorkingDirectoryMode.OutputDirectory, folders.OwnCutlistsDirectory);
        });
        if (!CanQueueCurrentCut()) return false;

        var request = CutRequestFactory.Create(source, preparation.FilePath, plan, framesPerSecond)
            .WithWorkingDirectory(preparation.WorkingDirectory);
        var savedCutlist = await BatchCutlistRequirement.EnsureSavedAsync(source, analysis.FileSizeBytes, plan,
            _lastSavedCutlistFilePath, preparation.OwnCutlistsDirectory,
            () => CanQueueCurrentCut() ? ShowCutlistSaveDialog(dialog, analysis, plan, engineKind) : null);
        if (savedCutlist is null || !CanQueueCurrentCut()) return false;

        var job = new BatchCutJob(engineKind, request)
        {
            EditingMode = mode, PreparationDecision = decision, UseOutputDirectoryForTemp = preparation.TempAtOutput,
            SavedCutlistPath = savedCutlist,
        };
        GetBatchCutWindow().Enqueue(job, preparation.CreateEngine,
            preparation.Exists ? BatchCutDecision.OutputExists(request.OutputFilePath) : decision);
        return true;

        bool CanQueueCurrentCut() => dialog.IsVisible && !_shutdownStarted &&
            ReferenceEquals(analysis, _viewModel.AnalysisResult) && StringComparer.OrdinalIgnoreCase.Equals(source, _viewModel.FilePath);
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

    private Func<IProgress<CutProgressUpdate>, ICutEngine> CaptureBatchEngine(CutEngineKind kind, OtrCanSettings otrCan)
    {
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
        if (kind == CutEngineKind.OtrCan)
        {
            var configured = new ConfiguredCutEngineFactory(factory, chooseAudioRecovery: (offer, _) =>
            {
                var decision = BatchCutDecision.FromAudioOffer(offer);
                return Task.FromException<AudioRecoveryChoice>(decision is null
                    ? offer.Failure : new BatchCutDecisionException(decision, offer.Failure));
            }, ffmpegSettings: ffmpeg);
            return progress => configured.Create(kind, otrCan, progress);
        }
        return progress => factory.Create(progress, new ConfiguredCutOutputAnalyzer(ffmpeg));

        string ResolveForBatch(BundledToolKind tool, string? path) =>
            resolver.TryResolve(tool, path) ?? resolver.GetBundledPath(tool);
    }
}

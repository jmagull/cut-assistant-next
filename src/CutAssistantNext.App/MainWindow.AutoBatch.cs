using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Analysis;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.State;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Core.Naming;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Cutting;
using Microsoft.Win32;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private bool _autoBatchPreparing;
    private Task? _autoBatchPreparationTask;
    private CancellationTokenSource? _autoBatchPreparationCancellation;

    private void AutoBatchSettings_Opened(object sender, RoutedEventArgs e) =>
        UpdateAutoBatchMotor(new AutoBatchSettingsStore().Load());

    private void UpdateAutoBatchMotor(CutEngineKind engine)
    {
        AutoBatchLightMenu.IsChecked = engine == CutEngineKind.OtrCanLight;
        AutoBatchMp4Menu.IsChecked = engine == CutEngineKind.Mp4Box;
        AutoBatchOtrMenu.IsChecked = engine == CutEngineKind.OtrCan;
    }

    private void AutoBatchMotor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { Tag: string name } || !Enum.TryParse<CutEngineKind>(name, out var engine)) return;
        var store = new AutoBatchSettingsStore();
        try { store.Save(engine); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Der Standard-Schnittmotor konnte nicht gespeichert werden.\n" + error.Message,
                "Auto-Batch-CAN", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateAutoBatchMotor(store.Load());
    }

    private async void AutoBatch_Click(object sender, RoutedEventArgs e)
    {
        if (!CanOpenMedia) return;
        _autoBatchPreparing = true;
        AutoBatchButton.IsEnabled = false;
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_mediaInputCancellation.Token);
        _autoBatchPreparationCancellation = cancellation;
        try
        {
            _autoBatchPreparationTask = PrepareAutoBatchSelectionAsync(cancellation.Token);
            await _autoBatchPreparationTask;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (!_shutdownStarted)
                MessageBox.Show(this, error.Message, "Auto-Batch-CAN", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoBatchPreparationCancellation = null;
            _autoBatchPreparationTask = null;
            _autoBatchPreparing = false;
            if (!_isClosed) AutoBatchButton.IsEnabled = true;
        }
    }

    private async Task PrepareAutoBatchSelectionAsync(CancellationToken token)
    {
        var folders = await Task.Run(() => new VideoFolderSettingsStore().Load(), token);
        var originalDirectory = await Task.Run(() => VideoFolderPathResolver.Resolve(folders.OriginalVideosDirectory), token);
        token.ThrowIfCancellationRequested();
        var picker = new OpenFileDialog
        {
            Title = "Auto-Batch-CAN – Videodateien auswählen",
            InitialDirectory = originalDirectory,
            Filter = "Videodateien (*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm)|*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm",
            CheckFileExists = true,
            Multiselect = true
        };
        if (picker.ShowDialog(this) != true) return;

        var engine = new AutoBatchSettingsStore().Load();
        await AutoBatchPreparation.ProcessSelectionAsync(picker.FileNames,
            (path, ct) => PrepareAutoBatchFileAsync(path, engine, ct),
            (path, status, message) =>
            {
                if (!_shutdownStarted) GetBatchCutWindow().RecordAutoPreparation(path, engine, status, message);
            }, token);
    }

    private async Task PrepareAutoBatchFileAsync(string path, CutEngineKind engine, CancellationToken token)
    {
        if (AutoBatchPreparation.ExclusionReason(path) is { } excluded)
        {
            GetBatchCutWindow().RecordAutoPreparation(path, engine, BatchCutStatus.Skipped, excluded);
            return;
        }
        var source = await MediaOpenRequest.ResolveAsync(path, Environment.CurrentDirectory, true, token);
        var identity = await Task.Run(() => BatchSourceIdentity.Read(source), token);
        MediaAnalysisResult analysis;
        using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
        {
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            analysis = await new ConfiguredFfprobeRunner(new FfmpegSettingsStore().Load,
                tool => new FfprobeRunner(tool)).RunAsync(source, timeout.Token);
        }
        if (AutoBatchPreparation.ExclusionReason(source, analysis) is { } detected)
        {
            GetBatchCutWindow().RecordAutoPreparation(source, engine, BatchCutStatus.Skipped, detected);
            return;
        }
        if (analysis.Duration is not { } duration || duration <= TimeSpan.Zero || analysis.VideoStreams.Count == 0)
            throw new InvalidDataException("Die Videodauer oder Videospur konnte nicht eindeutig ermittelt werden.");
        if (analysis.FileSizeBytes is { } size && size != identity.Length)
            throw new IOException("Die Originalaufnahme hat sich seit der Erfassung verändert.");
        var fps = CutMediaAnalysisValidator.GetFramesPerSecond(analysis);

        var settings = new CutlistSettingsStore().Load() ?? CutlistSettings.CreateDefault();
        var server = new CutlistServerSettingsStore().Load() ?? CutlistServerSettings.CreateDefault();
        var folders = new VideoFolderSettingsStore().Load();
        var context = new CutlistMediaContext(source, analysis, 0);
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        var client = new CutlistServerClient(http);
        var model = new CutlistSearchResultsViewModel(Path.GetFileName(source), settings.GetFavoriteAuthors());
        await model.SearchAsync(async ct =>
        {
            if (string.IsNullOrWhiteSpace(server.PersonalServerUrl)) return new([], "Nicht eingerichtet");
            if (!CutlistServerSettingsValidator.TryValidatePersonalServerUrl(server.PersonalServerUrl, out _))
                return new([], "Serveradresse in den Einstellungen ungültig.", true);
            return await CutlistServerSearch.SearchAsync(client, server.PersonalServerUrl, Path.GetFileName(source), ct);
        }, ct => Task.Run(() => new LocalCutlistDiscoveryService().SearchAsync(context, folders.OwnCutlistsDirectory, ct), ct), token);
        token.ThrowIfCancellationRequested();
        if (!model.Results.Any(row => row.CanLoad))
        {
            GetBatchCutWindow().RecordAutoPreparation(source, engine,
                model.HasIssue ? BatchCutStatus.Failed : BatchCutStatus.Skipped,
                "Keine geeignete Cutlist gefunden. " + model.Summary);
            return;
        }

        // This is the explicitly requested Cutlist selection, not a background notification.
        // Never set the editor, rating context, player position or current media in the main window.
        var dialog = new CutlistSearchResultsDialog(model) { Owner = this };
        var accepted = dialog.ShowDialog() == true;
        token.ThrowIfCancellationRequested();
        if (!accepted || dialog.SelectedResult is not { } selected)
        {
            GetBatchCutWindow().RecordAutoPreparation(source, engine, BatchCutStatus.Skipped, "Keine Cutlist ausgewählt.");
            return;
        }
        token.ThrowIfCancellationRequested();
        var imported = await CutlistSelectionReader.ReadAsync(selected, source, client.DownloadBytesAsync, token);
        var document = imported.Document;
        var notes = AutoBatchPreparation.CheckCompatibility(source, analysis, document, settings).ToList();
        var videoEnd = CutlistImportReview.GetVideoEnd(analysis, duration);
        var converted = CutlistFrameRateConversion.IsMismatch(document.General.FramesPerSecond, analysis.VideoStreams[0].FramesPerSecond);
        var preparedDocument = document;
        if (converted)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            preparedDocument = await CutlistFrameRateConversion.ConvertAsync(document, source, analysis, videoEnd,
                CreateCutlistFrameRunner(), timeout.Token);
        }

        VideoFrameWindow? tail = null;
        if (CutlistImportReview.NeedsTailProbe(preparedDocument.Cuts, videoEnd) ||
            converted && preparedDocument.Cuts[^1].End > videoEnd)
            tail = await ReadCutlistTailAsync(source, analysis, videoEnd);
        token.ThrowIfCancellationRequested();
        var review = CutlistImportReview.Analyze(preparedDocument, duration, analysis, tail);
        if (review.Fragment is not null)
            throw new AutoBatchDecisionRequiredException("Kurzer Behaltebereich am Videoende: Bitte die Schnittgrenzen im normalen CAN-Ablauf prüfen.");
        if (!string.IsNullOrWhiteSpace(review.FrameRateNotice)) notes.Add(review.FrameRateNotice);
        var plan = review.Plan;
        var stand = CutlistRangeSnapshot.FromPlan(plan);

        var naming = new CutNamingState(new NamingSettingsLoader().Load().DefaultNameTemplate,
            NameTemplateContextFactory.Create(Path.GetFileName(source)));
        if (!string.IsNullOrWhiteSpace(document.Info.SuggestedMovieName))
            naming = naming.UseConfirmedMovieName(document.Info.SuggestedMovieName, preserve: true);
        var target = await Task.Run(() => MovieOutputTargetResolver.Resolve(folders.CutVideosDirectory,
            naming.OutputMovieName ?? naming.SuggestedMovieName, source, allowBlockedTarget: true), token);
        var request = CutRequestFactory.Create(source, target.FilePath, plan, fps)
            .WithWorkingDirectory(folders.ResolveWorkingDirectory(target.FilePath));

        var scope = CutlistServerSettingsValidator.TryValidatePersonalServerUrl(server.PersonalServerUrl, out _)
            ? CutlistUploadHistory.ServerScope(server.PersonalServerUrl!) : null;
        var fromServer = imported.ServerSource is not null;
        var publishedBySelf = await Task.Run(() => _cutlistUploadHistory.HasPublishedRanges(
            source, analysis.FileSizeBytes, stand.Key, scope, document, null), token);
        var published = fromServer || publishedBySelf;
        await Task.Run(() => identity.Verify(source), token);
        var selection = await AutoBatchPreparation.ResolveStorageAsync(source, analysis, plan, imported,
            published, settings, folders, _cutlistUploadHistory, token);
        token.ThrowIfCancellationRequested();

        var match = CutlistRecordingIdentity.CompareSearchCandidate(source, document.General.ApplyToFile);
        var own = !fromServer && !converted && match == CutlistRecordingMatch.Exact &&
            _cutlistUploadHistory.IsOwn(document);
        var origin = _cutlistUploadHistory.ReadForeignOrigin(document);
        var protectedPath = imported.LocalFilePath;
        var canOverwrite = protectedPath is not null && LocalCutlistImport.CanOverwriteSource(protectedPath, match,
            fromServer || converted || document.General.OriginalFileSizeBytes != analysis.FileSizeBytes,
            (own, origin), document.Info.Author, settings.DefaultAuthor ?? string.Empty, folders.OwnCutlistsDirectory);
        var work = new CutlistWorkState();
        work.Import(plan, fromServer, own, own ? origin : stand.Key, protectedPath ?? selection.LocalPath,
            !canOverwrite, document);
        var captured = await Task.Run(() => CaptureBatchUpload(selection.LocalPath, source, analysis.FileSizeBytes,
            plan, work.CanClaimOwn(plan), scope, document), token);

        var ratings = new CutlistRatingWorkflow(new CutlistRatingSettingsStore());
        ratings.Use(imported.ServerSource, source, settings.DefaultAuthor ?? string.Empty, document.Info.Author);
        var rating = ratings.Current;
        var ratingKey = rating?.Source.Key;
        var rated = false;
        if (rating is not null && !await ratings.IsAvailableAsync(rating))
        {
            rated = await ratings.WasAcceptedAsync(rating);
            rating = null;
        }

        var decision = GetBatchPreparationDecision(engine, analysis, plan);
        await Task.Run(() => identity.Verify(source), token);
        token.ThrowIfCancellationRequested();
        var job = new BatchCutJob(engine, request)
        {
            IsAutoBatch = true, PreparationNotes = notes,
            EditingMode = new AppearanceSettingsStore().Load().CutEditing,
            PreparationDecision = decision,
            UseOutputDirectoryForTemp = folders.WorkingDirectoryMode == CutWorkingDirectoryMode.OutputDirectory,
            SavedCutlistPath = selection.LocalPath, DirectCutlistMode = selection.DirectMode,
            OwnCutlistUpload = captured.Upload,
            CutlistAlreadyUploaded = captured.Uploaded ?? publishedBySelf,
            CutlistRating = rating, RatingHistoryKey = ratingKey, CutlistAlreadyRated = rated,
            EditorSnapshot = new(identity, plan.MediaDuration, work.Capture(), naming, document.Info.Author,
                document.General.IntendedCutApplicationName, published,
                CutlistImportReview.NeedsTailProbe(CutlistKeepSegmentBuilder.Build(plan),
                    CutlistImportReview.GetVideoEnd(analysis, plan.MediaDuration)))
        };

        // Do not await the cut: the next selected film is prepared while the
        // existing window-owned queue processes the first one.
        _ = GetBatchCutWindow().EnqueueAutoAsync(job, initialDecision:
            target.Exists ? BatchCutDecision.OutputExists(target.FilePath) : decision);
    }
}
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;
using CutAssistantNext.Cutlists.Serialization;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Media.Playback;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutToolLayoutTests
{
    [Fact]
    public void BatchCanIsSecondInToolsAndOpensItsOwnWindow() => OnUiThread(window =>
    {
        var spotlight = Get<MenuItem>(window, "SpotlightMenuItem");
        var batch = Get<MenuItem>(window, "BatchCutMenuItem");
        var tools = Assert.IsType<MenuItem>(ItemsControl.ItemsControlFromItemContainer(batch));
        Assert.Equal("Werkzeuge", tools.Header);
        Assert.Same(spotlight, tools.Items[0]);
        Assert.Same(batch, tools.Items[1]);

        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.Show();
        batch.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        var batchWindow = Field<BatchCutWindow>(window, "_batchCutWindow");
        Assert.True(batchWindow.IsVisible);
        Assert.Equal("Batch-CAN – Schnittaufträge", batchWindow.Title);
        batchWindow.Close();
        Pump();
        Assert.False(batchWindow.IsVisible);
        batch.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Assert.Same(batchWindow, Field<BatchCutWindow>(window, "_batchCutWindow"));
        Assert.True(batchWindow.IsVisible);
    });

    [Fact]
    public void BatchWindowShowsEachResultAndKeepsLogsWithTheRightJob() => OnUiThread(_ =>
    {
        const string copyPhase = "Geprüfte Ausgabe ins Zielverzeichnis kopieren";
        const string diagnostic = "Dateiübernahme: technische Diagnose";
        var reviewOpened = new TaskCompletionSource<CutCompletionViewModel>(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new BatchCutWindow(() => true, (completion, index) =>
        {
            Assert.Equal(0, index);
            reviewOpened.TrySetResult(completion);
            return Task.CompletedTask;
        });
        var root = Path.Combine(Path.GetTempPath(), $"can-batch-ui-{Guid.NewGuid():N}");
        var first = Job("first", CutEngineKind.Mp4Box);
        var second = Job("second", CutEngineKind.OtrCan);
        var decision = Job("decision", CutEngineKind.Mp4Box);
        Directory.CreateDirectory(root);
        foreach (var job in new[] { first, second, decision })
            File.WriteAllText(job.Request.OriginalFilePath, "Schnittquelle");
        File.WriteAllText(decision.Request.OutputFilePath, "vorhandenes Ziel");
        try
        {
            window.Enqueue(first, _ => new BatchTestEngine((_, progress, _) =>
            {
                progress?.Report(new(CutProgressKind.Output, "MP4Box-Protokoll"));
                return Task.FromException(new IOException("Quelle fehlt"));
            }));
            Assert.Throws<IOException>(() => window.Enqueue(first, _ => throw new InvalidOperationException()));
            window.Enqueue(decision, _ => throw new InvalidOperationException("Dieser Motor darf nicht starten."));
            window.Enqueue(second, _ => new BatchTestEngine((request, progress, _) =>
            {
                progress?.Report(new(CutProgressKind.Output, "otr-can-Protokoll"));
                foreach (var percentage in new[] { 1, 24, 63 })
                    progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = percentage });
                progress?.Report(new(CutProgressKind.Output, diagnostic));
                progress?.Report(new(CutProgressKind.Output, diagnostic));
                progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = 91 });
                progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = 100 });
                progress?.Report(new(CutProgressKind.Progress, "Ohne Messwert"));
                progress?.Report(new(CutProgressKind.Progress, "Ohne Messwert"));
                File.WriteAllText(request.OutputFilePath, "geprüfte Ausgabe");
                return Task.CompletedTask;
            }));

            var cutting = Get<ListBox>(window, "CutJobs");
            var review = Get<ListBox>(window, "ReviewJobs");
            var decisions = Get<ListBox>(window, "DecisionJobs");
            var failed = Get<ListBox>(window, "FailedJobs");
            Assert.Equal(3, cutting.Items.Count);
            Assert.True(Get<Button>(window, "StartQueueButton").IsEnabled);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.False(Get<Button>(window, "StartQueueButton").IsEnabled);
            Assert.Empty(cutting.Items);
            Assert.Single(review.Items);
            Assert.Single(decisions.Items);
            Assert.Single(failed.Items);
            Assert.Equal(3, new[] { review, decisions, failed }.SelectMany(box => box.Items.Cast<BatchCutRow>())
                .Select(row => row.Job.Id).Distinct().Count());

            var protocol = Get<TextBox>(window, "ProtocolBox");
            failed.SelectedIndex = 0;
            Assert.Contains("Fehlgeschlagen", protocol.Text);
            Assert.Contains("Quelle fehlt", protocol.Text);
            Assert.Contains("MP4Box-Protokoll", protocol.Text);
            Assert.DoesNotContain("otr-can-Protokoll", protocol.Text);
            decisions.SelectedIndex = 0;
            Assert.Contains("Entscheidung erforderlich", protocol.Text);
            Assert.Contains("Der Zielname ist bereits belegt", protocol.Text);
            Assert.Equal("vorhandenes Ziel", File.ReadAllText(decision.Request.OutputFilePath));
            review.SelectedIndex = 0;
            Assert.Contains("Schnitt fertig – persönliche Prüfung ausstehend", protocol.Text);
            Assert.Equal(Visibility.Visible, Get<StackPanel>(window, "ReviewActions").Visibility);
            Assert.Contains(second.Request.OutputFilePath, protocol.Text);
            Assert.Contains("otr-can-Protokoll", protocol.Text);
            Assert.DoesNotContain("Quelle fehlt", protocol.Text);
            Assert.Equal(
                [$"{copyPhase} (63 %)", diagnostic, diagnostic, $"{copyPhase} (100 %)", "Ohne Messwert"],
                protocol.Text.Split(Environment.NewLine)
                    .Where(line => line.StartsWith(copyPhase, StringComparison.Ordinal) ||
                        line == diagnostic || line == "Ohne Messwert"));
            window.Dispatcher.BeginInvoke(new Action(() =>
                Get<Button>(window, "ReviewButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent))));
            RunOnDispatcher(() => reviewOpened.Task);
            Assert.Equal(second.Request.OutputFilePath, reviewOpened.Task.Result.OutputFilePath);
            var completed = Assert.IsType<BatchCutRow>(review.SelectedItem);
            Assert.False(window.ApproveReviewed(completed, () => false));
            Assert.Single(review.Items);
            Assert.True(window.ApproveReviewed(completed, () => true));
            Assert.Empty(review.Items);
            Assert.False(window.ApproveReviewed(completed, () => throw new InvalidOperationException()));
            Assert.Equal("geprüfte Ausgabe", File.ReadAllText(second.Request.OutputFilePath));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            File.Delete(second.Request.OutputFilePath);
            File.Delete(decision.Request.OutputFilePath);
            foreach (var job in new[] { first, second, decision })
                File.Delete(job.Request.OriginalFilePath);
            Directory.Delete(root);
        }

        BatchCutJob Job(string name, CutEngineKind kind) => new(kind,
            new CutRequest(Path.Combine(root, $"{name}.input.mp4"), Path.Combine(root, $"{name}.mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25, workingDirectory: root));
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DismissingAnInactiveBatchWindowDoesNotActivateItsOwner(bool closeUsingTitleBar) => OnUiThread(owner =>
    {
        owner.ShowActivated = false;
        owner.ShowInTaskbar = false;
        owner.Show();
        var window = new BatchCutWindow(() => true)
        {
            Owner = owner, ShowActivated = false, ShowInTaskbar = false
        };
        var ownerActivations = 0;
        var closed = false;
        try
        {
            window.Show();
            Pump();
            Assert.False(window.IsActive);
            owner.Activated += (_, _) => ownerActivations++;
            window.Closed += (_, _) => closed = true;
            if (closeUsingTitleBar)
                window.Close();
            else
                Get<Button>(window, "CloseButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump();
            Assert.True(owner.IsVisible);
            Assert.Equal(0, ownerActivations);
            Assert.False(window.IsVisible);
            Assert.False(closed);
            Assert.False(owner.Topmost);
        }
        finally { RunOnDispatcher(window.CloseFromOwnerAsync); }
        Assert.True(closed);
    });

    [Fact]
    public void ClosingBatchWindowKeepsRunningAndOwnerShutdownCancelsWithoutStartingNext() => OnUiThread(host =>
    {
        var window = new BatchCutWindow(() => true) { ShowActivated = false, ShowInTaskbar = false };
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var root = Path.Combine(Path.GetTempPath(), $"can-batch-close-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var source = Path.Combine(root, "source.mp4");
        var savedCutlist = source + ".cutlist";
        File.WriteAllText(source, "Schnittquelle");
        var cutlist = new CutlistDocument(
            new CutlistGeneralMetadata { ApplyToFile = "source.mp4", NoOfCuts = 1 },
            [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], new CutlistInfoMetadata());
        CutlistFileWriter.WriteSafely(savedCutlist, cutlist);
        var cutlistBytes = File.ReadAllBytes(savedCutlist);
        BatchCutJob Job(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
            { SavedCutlistPath = savedCutlist };
        var completed = Job("completed");
        var called = false;
        window.Show();
        var closed = false;
        try
        {
            window.Enqueue(completed, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "Fertiger Film");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            window.Enqueue(Job("one"), _ => new BatchTestEngine((_, _, token) =>
            {
                entered.TrySetResult();
                return Task.Delay(Timeout.Infinite, token);
            }));
            window.Enqueue(Job("two"), _ => { called = true; throw new InvalidOperationException(); });
            _ = window.Dispatcher.Invoke(window.StartWaitingAsync);
            RunOnDispatcher(() => entered.Task);
            window.Close();
            Pump();
            Assert.False(window.IsVisible);
            Assert.True(window.IsRunning);
            Assert.True(window.HasOpenJobs);

            RunOnDispatcher(window.CloseFromOwnerAsync);
            closed = true;
            Assert.False(called);
            var cancelled = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "FailedJobs").Items));
            Assert.Equal("Vom Anwender abgebrochen", cancelled.StatusText);
            var pending = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "CutJobs").Items));
            Assert.Equal("Nicht gestartet", pending.StatusText);
            Assert.Equal("Fertiger Film", File.ReadAllText(completed.Request.OutputFilePath));
            Assert.Equal(cutlistBytes, File.ReadAllBytes(savedCutlist));
            Assert.Equal(TimeSpan.FromSeconds(1), Assert.Single(CutlistFileReader.Read(savedCutlist).Cuts).Duration);

            var reopened = new BatchCutWindow(() => true);
            try { Assert.False(reopened.HasOpenJobs); }
            finally { RunOnDispatcher(reopened.CloseFromOwnerAsync); }
        }
        finally
        {
            if (!closed) RunOnDispatcher(window.CloseFromOwnerAsync);
            File.Delete(completed.Request.OutputFilePath);
            File.Delete(savedCutlist);
            File.Delete(source);
            Directory.Delete(root);
        }
    });

    private static void RunOnDispatcher(Func<Task> action)
    {
        var dispatcher = Dispatcher.CurrentDispatcher;
        var frame = new DispatcherFrame();
        var task = dispatcher.Invoke(action).WaitAsync(TimeSpan.FromSeconds(10));
        _ = task.ContinueWith(_ => dispatcher.BeginInvoke(new Action(() => frame.Continue = false)),
            TaskScheduler.Default);
        Dispatcher.PushFrame(frame);
        task.GetAwaiter().GetResult();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BatchCompletionUpdatesBannersWithoutChangingWindowActivation(bool hideBatch) => OnUiThread(host =>
    {
        host.ShowActivated = false;
        host.ShowInTaskbar = false;
        host.Show();
        Get<MenuItem>(host, "BatchCutMenuItem").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        var window = Field<BatchCutWindow>(host, "_batchCutWindow");
        var mainBanner = Get<BatchRunBanner>(host, "MainBatchBanner");
        var batchBanner = Get<BatchRunBanner>(window, "RunBanner");
        var mainBar = (ProgressBar)mainBanner.FindName("BatchProgress");
        var batchBar = (ProgressBar)batchBanner.FindName("BatchProgress");
        var measured = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.RunningStatusChanged += status =>
        {
            if (status?.Percentage == 42 && status.Detail.Contains("Auftrag 2 von 2", StringComparison.Ordinal))
                measured.TrySetResult();
        };
        var source = Path.GetTempFileName();
        var first = Job("first", CutEngineKind.Mp4Box);
        var second = Job("second", CutEngineKind.OtrCan);
        try
        {
            window.Enqueue(first, _ => new BatchTestEngine((_, _, _) => throw new IOException("Testfehler")));
            window.Enqueue(second, _ => new BatchTestEngine(async (request, progress, token) =>
            {
                progress?.Report(new(CutProgressKind.Progress, "Segmente verarbeiten") { Percentage = 42 });
                await finish.Task.WaitAsync(token);
                File.WriteAllText(request.OutputFilePath, "Ergebnis");
            }));
            Assert.Equal(Visibility.Collapsed, mainBanner.Visibility);
            var run = Dispatcher.CurrentDispatcher.Invoke(window.StartWaitingAsync);
            Assert.Equal(Visibility.Visible, mainBanner.Visibility);
            Assert.Equal(Visibility.Visible, batchBanner.Visibility);
            Assert.True(mainBar.IsIndeterminate);
            Assert.True(batchBar.IsIndeterminate);
            if (hideBatch)
            {
                window.Close();
                Pump();
            }
            Assert.Equal(!hideBatch, window.IsVisible);
            Assert.False(host.ConfirmBatchDeparture(() => false));
            Assert.True(window.IsRunning);
            RunOnDispatcher(() => measured.Task);
            var detail = Assert.IsType<TextBlock>(mainBanner.FindName("BatchDetail")).Text;
            Assert.Contains(Path.GetFileName(second.Request.OutputFilePath), detail);
            Assert.Contains("otr-can", detail, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Segmente verarbeiten", detail);
            Assert.False(mainBar.IsIndeterminate);
            Assert.Equal(42, mainBar.Value);
            Assert.Equal(mainBar.Value, batchBar.Value);
            var ownerWasActive = host.IsActive;
            var batchWasActive = window.IsActive;
            var activationChanges = 0;
            host.Activated += (_, _) => activationChanges++;
            host.Deactivated += (_, _) => activationChanges++;
            window.Activated += (_, _) => activationChanges++;
            window.Deactivated += (_, _) => activationChanges++;
            finish.TrySetResult();
            RunOnDispatcher(() => run);
            Assert.Equal(0, activationChanges);
            Assert.Equal(ownerWasActive, host.IsActive);
            Assert.Equal(batchWasActive, window.IsActive);
            Assert.False(host.Topmost);
            Assert.Equal(Visibility.Visible, mainBanner.Visibility);
            Assert.Equal(Visibility.Collapsed, batchBanner.Visibility);
            Assert.Equal(!hideBatch, window.IsVisible);
            Assert.Equal(1, window.CompletionNotice!.Ready);
            Assert.Equal(1, window.CompletionNotice.Failed);
            Assert.Contains("Ergebnisse zur Prüfung bereit", Assert.IsType<TextBlock>(mainBanner.FindName("CompletionHeading")).Text);
            Assert.Contains("Fehlgeschlagen: 1", Assert.IsType<TextBlock>(mainBanner.FindName("CompletionDetail")).Text);
            Assert.IsType<Button>(mainBanner.FindName("OpenBatchButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(window.IsVisible);
            Assert.IsType<Button>(mainBanner.FindName("DismissCompletionButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(Visibility.Collapsed, mainBanner.Visibility);
            Assert.Null(window.CompletionNotice);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            typeof(MainWindow).GetField("_batchCutWindow", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(host, null);
            File.Delete(first.Request.OutputFilePath);
            File.Delete(second.Request.OutputFilePath);
            File.Delete(source);
        }

        BatchCutJob Job(string name, CutEngineKind kind) => new(kind,
            new CutRequest(source, source + "." + name + ".mp4", [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void OwnCutlistUploadRequiresConsentAndKeepsApprovedResultOnFailure() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-upload-").FullName;
        var source = Path.Combine(root, "source.mp4");
        var cutlistPath = source + ".cutlist";
        File.WriteAllText(source, "Testquelle");
        var cuts = new[] { new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(1)) };
        var document = new CutlistDocument(new CutlistGeneralMetadata { ApplyToFile = "source.mp4", NoOfCuts = 1 },
            [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))],
            new CutlistInfoMetadata { Author = "Lokaler Autor", SuggestedMovieName = "Mein Film" });
        CutlistFileWriter.WriteSafely(cutlistPath, document);
        var original = File.ReadAllBytes(cutlistPath);
        var persisted = CutlistFileReader.Read(cutlistPath);
        var historyPath = Path.Combine(root, "history");
        var history = new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath);
        Assert.Null(history.CaptureOwn(cutlistPath, persisted));
        history.RememberOwn(document);
        var upload = Assert.IsType<CutAssistantNext.App.Services.BatchCutlistUpload>(
            new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath).CaptureOwn(cutlistPath, persisted));
        var calls = 0;
        var window = new BatchCutWindow(() => true, upload: request =>
        {
            Assert.Equal(upload, request);
            Assert.Equal("source.mp4.cutlist", request.FileName);
            if (++calls == 1) throw new IOException("Testserver nicht erreichbar");
            history.RememberUploaded(request.Fingerprint);
            return Task.FromResult(new CutAssistantNext.App.Services.CutlistUploadResult("42", "OK"));
        }, wasUploaded: history.WasUploaded);
        try
        {
            Enqueue("own-one", true);
            Enqueue("own-two", true);
            Enqueue("foreign", false);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(3, window.CompletionNotice!.Ready);
            Assert.Equal(0, window.CompletionNotice.Decisions);
            var list = Get<ListBox>(window, "ReviewJobs");
            var first = Assert.IsType<BatchCutRow>(list.Items[0]);
            var other = Assert.IsType<BatchCutRow>(list.Items[1]);
            var foreign = Assert.IsType<BatchCutRow>(list.Items[2]);
            Assert.False(window.CanUploadReviewed(first));
            Assert.True(window.ApproveReviewed(first, () => true));
            Assert.True(window.ApproveReviewed(other, () => true));
            Assert.True(window.ApproveReviewed(foreign, () => true));
            Assert.True(first.IsApproved);
            Assert.Equal(0, window.CompletionNotice!.Ready);
            Assert.True(window.HasOpenJobs);
            Assert.Equal(2, window.CompletionNotice!.FollowUps);
            Assert.DoesNotContain(foreign, list.Items.Cast<BatchCutRow>());
            Assert.False(window.CanUploadReviewed(foreign));
            Assert.True(window.CanUploadReviewed(first));

            list.SelectedItem = first;
            Assert.Equal(Visibility.Visible, Get<Button>(window, "UploadCutlistButton").Visibility);
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(first, () => false)));
            Assert.Equal(0, calls);

            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(first, () => true)));
            Assert.True(first.IsApproved);
            Assert.True(window.CanUploadReviewed(first));
            Assert.Contains("Upload fehlgeschlagen", first.UploadMessage);
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(first, () => true)));
            Assert.True(first.IsApproved);
            Assert.Contains("Server-ID 42", first.UploadMessage);
            Assert.False(window.CanUploadReviewed(first));
            Assert.False(window.CanUploadReviewed(other));
            Assert.Empty(list.Items);
            Assert.False(window.HasOpenJobs);
            Assert.Equal(0, window.CompletionNotice!.FollowUps);
            Assert.Contains("Freigegeben: 3", Get<TextBlock>(window, "QueueStatus").Text);
            Assert.True(new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath).WasUploaded(upload.Fingerprint));
            Assert.Equal(original, File.ReadAllBytes(cutlistPath));
            Assert.Equal(2, calls);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        void Enqueue(string name, bool own) => window.Enqueue(
            new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), cuts, 25))
            { SavedCutlistPath = cutlistPath, OwnCutlistUpload = own ? upload : null },
            _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "Ergebnis");
                return Task.CompletedTask;
            }));
    });

    [Fact]
    public void BatchKeepsPendingRatingAndHidesExplicitlySkippedUpload()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-follow-up-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var rating = new CutAssistantNext.App.Services.UsedCutlistRatingContext(
            CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source);
        var calls = 0;
        var window = new BatchCutWindow(() => true, upload: _ => throw new InvalidOperationException(),
            rate: context => { Assert.Same(rating, context); return Task.FromResult(++calls == 2); });
        try
        {
            var rated = Make("rated", CutEngineKind.OtrCan) with { CutlistRating = rating };
            var skipped = Make("skipped", CutEngineKind.Mp4Box) with
            { OwnCutlistUpload = new("movie.cutlist", "movie.mp4", "owned", [1]) };
            foreach (var job in new[] { rated, skipped, Make("pending", CutEngineKind.Mp4Box) })
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "result");
                    return Task.CompletedTask;
                }));
            RunOnDispatcher(window.StartWaitingAsync);

            var list = Get<ListBox>(window, "ReviewJobs");
            var ratedRow = (BatchCutRow)list.Items[0];
            var skippedRow = (BatchCutRow)list.Items[1];
            Assert.True(window.OwnsRating(rating.Source.Key));
            Assert.True(window.ApproveReviewed(ratedRow, () => true));
            Assert.True(window.ApproveReviewed(skippedRow, () => true));
            Assert.Equal(2, window.CompletionNotice!.FollowUps);
            Assert.Equal(1, window.CompletionNotice.Ready);

            list.SelectedItem = skippedRow;
            Get<Button>(window, "ContinueWithoutUploadButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(window.CanUploadReviewed(skippedRow));
            Assert.DoesNotContain(skippedRow, list.Items.Cast<BatchCutRow>());

            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(ratedRow)));
            Assert.Contains(ratedRow, list.Items.Cast<BatchCutRow>());
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(ratedRow)));
            Assert.DoesNotContain(ratedRow, list.Items.Cast<BatchCutRow>());
            Assert.Single(list.Items);
            Assert.Equal(0, window.CompletionNotice.FollowUps);
            Assert.Contains("Freigegeben: 2", Get<TextBlock>(window, "QueueStatus").Text);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name, CutEngineKind engine) => new(engine,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void BatchRetryUsesNewSettingsAndKeepsTheWholeRunningSnapshot()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-tool-snapshot-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var current = "old";
        var calls = new List<(string Tool, CutRequest Request)>();
        var window = new BatchCutWindow(() => true, captureEngines: () =>
        {
            var frozen = current;
            return (_, _) => new BatchTestEngine((request, _, _) =>
            {
                calls.Add((frozen, request));
                if (calls.Count == 1)
                {
                    current = "new";
                    throw new IOException("Falsches Werkzeug");
                }
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            });
        });
        var first = Make("first", CutEngineKind.Mp4Box);
        var second = Make("second", CutEngineKind.OtrCan);
        try
        {
            window.Enqueue(first);
            window.Enqueue(second);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(["old", "old"], calls.Select(call => call.Tool));

            Get<ListBox>(window, "FailedJobs").SelectedIndex = 0;
            Get<Button>(window, "RetryButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(["old", "old", "new"], calls.Select(call => call.Tool));
            Assert.Same(first.Request, calls[^1].Request);
            var retry = Get<ListBox>(window, "ReviewJobs").Items.Cast<BatchCutRow>()
                .Single(row => row.Job.Id == first.Id);
            Assert.Equal(first.SavedCutlistPath, retry.Job.SavedCutlistPath);
            Assert.Contains("Falsches Werkzeug", retry.DescribeProtocol());
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name, CutEngineKind engine) => new(engine,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25)) { SavedCutlistPath = name + ".cutlist" };
    });

    private sealed class BatchTestEngine(Func<CutRequest, IProgress<CutProgressUpdate>?, CancellationToken, Task> run) : ICutEngine
    {
        public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
            run(request, progress, cancellationToken);
    }

    [Fact]
    public void FourCutTooltipsFollowConfiguredKeysInEveryLayoutAndMode() => OnUiThread(window =>
    {
        var shortcuts = new PlaybackShortcuts();
        typeof(MainWindow).GetField("_shortcuts", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(window, shortcuts);
        var refresh = typeof(MainWindow).GetMethod("UpdateShortcutTooltips", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        (PlaybackShortcut Action, string ButtonName, string Caption, string DefaultKey, ShortcutGesture Custom, string CustomKey)[] bindings =
        {
            (PlaybackShortcut.CutStart, "CutStartButton", "Schnittanfang setzen", "A", new(Key.Q), "Q"),
            (PlaybackShortcut.CutEnd, "CutEndButton", "Schnittende setzen", "E", new(Key.W), "W"),
            (PlaybackShortcut.VideoStart, "VideoStartButton", "Videoanfang setzen", "Umschalt + A", new(Key.R, ModifierKeys.Shift), "Umschalt + R"),
            (PlaybackShortcut.VideoEnd, "VideoEndButton", "Videoende setzen", "Umschalt + E", new(Key.T, ModifierKeys.Control), "Strg + T"),
        };

        refresh.Invoke(window, null);
        foreach (var binding in bindings)
            Assert.Equal($"{binding.Caption} ({binding.DefaultKey})", Get<Button>(window, binding.ButtonName).ToolTip);

        foreach (var binding in bindings)
            Assert.Null(shortcuts.Assign(binding.Action, binding.Custom));
        refresh.Invoke(window, null);
        foreach (var mode in new[] { CutEditingMode.Remove, CutEditingMode.Keep })
        {
            plan.Initialize(TimeSpan.FromSeconds(12), mode);
            foreach (var layout in new[] { InterfaceLayout.Standard, InterfaceLayout.PowerUser, InterfaceLayout.PowerUser2 })
            {
                window.ApplyCutToolLayout(layout);
                Pump();
                foreach (var binding in bindings)
                {
                    var button = Get<Button>(window, binding.ButtonName);
                    Assert.Equal($"{binding.Caption} ({binding.CustomKey})", button.ToolTip);
                    Assert.True(ToolTipService.GetShowOnDisabled(button));
                }
            }
        }

        foreach (var binding in bindings)
            Assert.Null(shortcuts.Assign(binding.Action, new ShortcutGesture(Key.None)));
        refresh.Invoke(window, null);
        foreach (var binding in bindings)
        {
            Assert.Equal(binding.Caption, Get<Button>(window, binding.ButtonName).ToolTip);
            Assert.Null(shortcuts.Reset(binding.Action));
        }
        refresh.Invoke(window, null);
        foreach (var binding in bindings)
            Assert.Equal($"{binding.Caption} ({binding.DefaultKey})", Get<Button>(window, binding.ButtonName).ToolTip);
    });

    [Fact]
    public void ProtocolWindowKeepsAllLinesScrollableAndFailureVisible() => OnUiThread(_ =>
    {
        var vm = new Mp4BoxProgressViewModel(); vm.MarkRunning();
        vm.ApplyProgress(new(CutProgressKind.Output, string.Join("\n", Enumerable.Range(0, 6000).Select(i => $"message {i} " + new string('x', 200)))));
        var settingsPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "can-protocol62-" + Guid.NewGuid().ToString("N"), "windows.json");
        var dialog = new Mp4BoxProgressDialog(vm, windowSettingsStore: new WindowSettingsStore(settingsPath));
        try
        {
            dialog.Show(); dialog.UpdateLayout(); Pump();
            var text = (TextBox)dialog.FindName("ProtocolTextBox");
            Assert.Equal(vm.ProtocolText, text.Text);
            Assert.True(text.ExtentHeight > text.ViewportHeight); Assert.True(text.ViewportHeight > 0);
            Assert.True(text.ExtentWidth > text.ViewportWidth);
            text.ScrollToHome(); Pump(); Assert.Equal(0, text.VerticalOffset);
            text.ScrollToEnd(); Pump(); Assert.True(text.VerticalOffset > 0);
            ((Expander)dialog.FindName("ProtocolExpander")).IsExpanded = false;
            vm.MarkFailedException(new IOException("Write Error at 24%", new IOException("Full native technical detail")));
            dialog.MarkOperationCompleted(false); Pump();
            var status = (TextBlock)dialog.FindName("OperationStatus");
            Assert.True(status.IsVisible); Assert.Equal(FontWeights.Bold, status.FontWeight);
            Assert.Equal(Color.FromRgb(0xB9, 0x1C, 0x1C), ((SolidColorBrush)status.Foreground).Color);
            Assert.Contains("Write Error", status.Text); Assert.Contains("Full native technical detail", text.Text);
            Assert.Contains("message 0 ", text.Text); Assert.Equal(vm.ProtocolText, text.Text);
            Assert.False(vm.ShouldAutoClose);
        }
        finally
        {
            dialog.MarkOperationCompleted(false); dialog.Close();
            var folder = System.IO.Path.GetDirectoryName(settingsPath)!;
            if (System.IO.Directory.Exists(folder)) System.IO.Directory.Delete(folder, true);
        }
    });

    [Fact]
    public void Build62AllTransitionsKeepStandardAndPower2MarkerOrder() => OnUiThread(window =>
    {
        var names = new[] { "VideoStartButton", "CutStartButton", "CutEndButton", "VideoEndButton" };
        var controls = names.Select(name => Get<Button>(window, name)).ToArray();
        foreach (var layout in new[] { InterfaceLayout.Standard, InterfaceLayout.PowerUser, InterfaceLayout.PowerUser2,
            InterfaceLayout.PowerUser, InterfaceLayout.Standard, InterfaceLayout.PowerUser2, InterfaceLayout.Standard })
        {
            window.ApplyCutToolLayout(layout); Pump();
            Assert.Equal(controls, names.Select(name => Get<Button>(window, name)));
            if (layout == InterfaceLayout.Standard)
                Assert.Equal(controls, Get<WrapPanel>(window, "CutMarkersPanel").Children.OfType<Button>());
            else if (layout == InterfaceLayout.PowerUser2)
                for (var i = 0; i < names.Length; i++) AssertCell(window, names[i], "Power2MarkersGrid", 0, i * 2);
            else
            {
                AssertCell(window, "VideoStartButton", "PowerCutMarkersGrid", 0, 0);
                AssertCell(window, "VideoEndButton", "PowerCutMarkersGrid", 0, 2);
                AssertCell(window, "CutStartButton", "PowerCutMarkersGrid", 2, 0);
                AssertCell(window, "CutEndButton", "PowerCutMarkersGrid", 2, 2);
            }
        }
    });

    [Fact]
    public void KeepModeLabelsAndSharedTableBindingsSurviveLayoutChanges() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.FromSeconds(100), CutEditingMode.Keep);
        plan.SetStart(TimeSpan.FromSeconds(10)); plan.SetEnd(TimeSpan.FromSeconds(20));
        foreach (var power in new[] { false, true, false })
        {
            window.ApplyCutToolLayout(power); Pump();
            Assert.Equal("Behalteanfang setzen", Get<Button>(window, "CutStartButton").Content);
            Assert.Equal("Behalteende setzen", Get<Button>(window, "CutEndButton").Content);
            Assert.Same(plan.MarkedSegments, Get<DataGrid>(window, "RemoveSegmentsGrid").ItemsSource);
            Assert.Same(plan.MarkedSegments, Get<CutTimelineTrack>(window, "CutTimelineTrack").RemoveSegments);
            Assert.Equal(CutEditingMode.Keep, Get<CutTimelineTrack>(window, "CutTimelineTrack").EditingMode);
            Assert.True(BindingOperations.IsDataBound(Get<Button>(window, "CutStartButton"), ContentControl.ContentProperty));
        }
    });

    [Fact]
    public void PowerUserToolsUseTheRequestedOrderAndKeepTheSameButtons() => OnUiThread(window =>
    {
        var start = Get<Button>(window, "VideoStartButton");
        var table = Get<DataGrid>(window, "RemoveSegmentsGrid");
        var tableParent = table.Parent;
        window.ApplyCutToolLayout(true);
        Assert.Same(start, Get<Button>(window, "VideoStartButton"));
        Assert.Same(tableParent, table.Parent);
        AssertCell(window, "VideoStartButton", "PowerCutMarkersGrid", 0, 0);
        AssertCell(window, "CutStartButton", "PowerCutMarkersGrid", 2, 0);
        AssertCell(window, "CutEndButton", "PowerCutMarkersGrid", 2, 2);
        AssertCell(window, "VideoEndButton", "PowerCutMarkersGrid", 0, 2);
        AssertCell(window, "RemoveCutSegmentButton", "PowerCutActionsGrid", 0, 0);
        Assert.Equal(HorizontalAlignment.Right, Get<Button>(window, "RemoveCutSegmentButton").HorizontalAlignment);
        AssertCell(window, "CutMp4BoxButton", "PowerCutEnginesGrid", 0, 0);
        AssertCell(window, "CutOtrCanButton", "PowerCutEnginesGrid", 0, 2);
        AssertCell(window, "ReopenCutReviewButton", "PowerCutEnginesGrid", 1, 0);
        Assert.Equal(3, Grid.GetColumnSpan(Get<Button>(window, "ReopenCutReviewButton")));
        AssertCell(window, "LoadCutlistButton", "PowerCutlistsGrid", 0, 0);
        AssertCell(window, "LoadServerCutlistButton", "PowerCutlistsGrid", 0, 2);
        AssertCell(window, "GenerateCutlistButton", "PowerCutlistsGrid", 2, 0);
        AssertCell(window, "UploadCutlistButton", "PowerCutlistsGrid", 2, 2);
        AssertCell(window, "NamingSettingsButton", "PowerNamingGrid", 0, 0);
        Assert.True(Grid.GetRow(Get<Grid>(window, "PowerCutEnginesGrid")) <
            Grid.GetRow(Get<Grid>(window, "PowerCutlistsGrid")));
    });

    [Fact]
    public void RoundTripsRestoreStandardOrderLabelsAndGeometry() => OnUiThread(window =>
    {
        var markers = Get<WrapPanel>(window, "CutMarkersPanel");
        var pending = Get<WrapPanel>(window, "PendingStartPanel");
        var actions = Get<WrapPanel>(window, "CutActionsPanel");
        var markerChildren = markers.Children.Cast<UIElement>().ToArray();
        var pendingChildren = pending.Children.Cast<UIElement>().ToArray();
        var actionChildren = actions.Children.Cast<UIElement>().ToArray();
        var buttons = markerChildren.Concat(pendingChildren).Concat(actionChildren).OfType<Button>()
            .Select(button => new
            {
                Button = button,
                button.Content,
                button.MinWidth,
                button.Height,
                button.Margin,
                button.Padding,
                button.HorizontalAlignment,
                button.ContentTemplate
            }).ToArray();
        for (var repeat = 0; repeat < 3; repeat++)
        {
            window.ApplyCutToolLayout(true);
            window.ApplyCutToolLayout(false);
            Assert.Equal(markerChildren, markers.Children.Cast<UIElement>());
            Assert.Equal(pendingChildren, pending.Children.Cast<UIElement>());
            Assert.Equal(actionChildren, actions.Children.Cast<UIElement>());
            foreach (var original in buttons)
            {
                Assert.Equal(original.Content, original.Button.Content);
                Assert.Equal(original.MinWidth, original.Button.MinWidth);
                Assert.Equal(original.Height, original.Button.Height);
                Assert.Equal(original.Margin, original.Button.Margin);
                Assert.Equal(original.Padding, original.Button.Padding);
                Assert.Equal(original.HorizontalAlignment, original.Button.HorizontalAlignment);
                Assert.Same(original.ContentTemplate, original.Button.ContentTemplate);
            }
            Assert.Equal(Visibility.Visible, Get<TextBlock>(window, "StandardCutHeader").Visibility);
            Assert.Equal(Visibility.Collapsed, Get<Grid>(window, "PowerCutActionsGrid").Visibility);
        }
    });

    [Fact]
    public void CutBindingsAndClickHandlersSurviveMovingTools() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.FromMinutes(20));
        var start = Get<Button>(window, "VideoStartButton");
        var delete = Get<Button>(window, "RemoveCutSegmentButton");
        var loupe = Get<Button>(window, "FrameLoupeButton");
        foreach (var power in new[] { true, false, true })
        {
            window.ApplyCutToolLayout(power);
            Pump();
            Assert.True(BindingOperations.IsDataBound(start, UIElement.IsEnabledProperty));
            Assert.True(BindingOperations.IsDataBound(delete, UIElement.IsEnabledProperty));
            Assert.True(BindingOperations.IsDataBound(loupe, FrameworkElement.ToolTipProperty));
            Assert.False(delete.IsEnabled);
            start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(TimeSpan.Zero, plan.PendingStart);
            plan.SetEnd(TimeSpan.FromSeconds(2));
            plan.SelectedRemoveSegment = plan.RemoveSegments.Single();
            Pump();
            Assert.True(delete.IsEnabled);
            delete.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(plan.RemoveSegments);
            Pump();
            Assert.False(delete.IsEnabled);
        }
    });

    [Fact]
    public void PendingTimeKeepsFullHoursAndMotorDetailsRemainAccessible() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.MaxValue);
        window.ApplyCutToolLayout(true);
        plan.SetStart(TimeSpan.FromHours(12345) + TimeSpan.FromMilliseconds(678));
        Pump();
        var time = Get<TextBlock>(window, "PendingStartTime");
        Assert.Equal("12345:00:00.678", time.Text);
        Assert.Equal(150, Get<Grid>(window, "PowerPendingGrid").ColumnDefinitions[1].Width.Value);
        AssertCell(window, "FrameLoupeButton", "PowerPendingGrid", 0, 2);
        Assert.Equal("MP4Box (schnell)", Get<Button>(window, "CutMp4BoxButton").Content);
        Assert.Equal("Schneiden MP4Box (schnell)", Get<Button>(window, "CutMp4BoxButton").ToolTip);
        Assert.Equal("otr-can (framegenau)", Get<Button>(window, "CutOtrCanButton").Content);
        Assert.Equal("Schneiden otr-can (framegenau, langsam)", Get<Button>(window, "CutOtrCanButton").ToolTip);
    });

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    public void RenderedCutCellsKeepTimesAndMarkOnlyMatchingBoundaries(bool keep, int layout) => OnUiThread(window =>
    {
        var mode = keep ? CutEditingMode.Keep : CutEditingMode.Remove;
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        var duration = TimeSpan.FromSeconds(12);
        var keyframeTimes = new[] { 0, 1200, 3000, 7280 };
        var timeline = new VideoFrameWindow(0, new VideoTimeBase(1, 1000), 0, 0,
            keyframeTimes.Select(pts => new VideoFrameInfo(0, pts, null, null, null, true, "I")).ToArray());
        var keyframes = VideoKeyframeIndex.Create(timeline, 0, duration, 0);
        var navigation = Field<KeyframeNavigationViewModel>(window, "_keyframeNavigation");
        typeof(KeyframeNavigationViewModel).GetField("_index", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(navigation, keyframes);

        // Exercise the production XAML and the actual layout without showing a window to the user.
        window.ApplyCutToolLayout((InterfaceLayout)layout);
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -10000;
        window.Top = -10000;
        window.Width = 1340;
        window.Height = 950;
        window.Show();
        Pump();

        var grid = Get<DataGrid>(window, "RemoveSegmentsGrid");
        plan.Initialize(duration, mode);
        plan.SetStart(TimeSpan.FromMilliseconds(1200));
        plan.SetEnd(TimeSpan.FromMilliseconds(2440));
        plan.SetStart(TimeSpan.FromMilliseconds(4360));
        plan.SetEnd(TimeSpan.FromMilliseconds(7280));
        VerifyRows(2);

        var previous = plan.MarkedSegments[0];
        plan.Replace(previous, TimeSpan.FromMilliseconds(1240), TimeSpan.FromMilliseconds(3000));
        VerifyRows(2);

        var saved = CutlistParser.Parse("""
            [General]
            NoOfCuts=2
            FramesPerSecond=25
            [Cut0]
            Start=1.2
            Duration=1.24
            [Cut1]
            Start=3
            Duration=4.28
            [Info]
            RatingByAuthor=0
            """);
        plan.LoadCutPlan(CutlistCutPlanBuilder.Build(saved, duration));
        VerifyRows(keep ? 2 : 3);

        void VerifyRows(int expected)
        {
            Pump();
            Assert.Equal(expected, grid.Items.Count);
            foreach (var row in plan.MarkedSegments)
            {
                grid.ScrollIntoView(row);
                grid.UpdateLayout();
                Pump();
                for (int col = 0; col < grid.Columns.Count; col++)
                {
                    var cell = grid.Columns[col].GetCellContent(row);
                    Assert.NotNull(cell);
                    var present = cell is ContentPresenter presenter ? VisualTreeHelper.GetChild(presenter, 0) : cell;
                    var (value, isBoundary) = col switch
                    {
                        0 => (row.Start, true),
                        1 => (row.End, true),
                        _ => (row.Duration, false)
                    };
                    if (isBoundary)
                    {
                        var panel = Assert.IsType<StackPanel>(present);
                        var time = Assert.IsType<TextBlock>(panel.Children[0]);
                        var marker = Assert.IsType<TextBlock>(panel.Children[1]);
                        VerifyTime(time, value);
                        Assert.Equal("K", marker.Text);
                        Assert.Equal(keyframes.Contains(value) ? Visibility.Visible : Visibility.Collapsed, marker.Visibility);
                        if (marker.Visibility == Visibility.Visible)
                        {
                            Assert.True(marker.ActualWidth > 0);
                            Assert.True(marker.TranslatePoint(new Point(), panel).X >= time.ActualWidth);
                            Assert.Equal(Color.FromRgb(0x1D, 0x4E, 0xD8), Assert.IsType<SolidColorBrush>(marker.Foreground).Color);
                        }
                    }
                    else
                    {
                        VerifyTime(Assert.IsType<TextBlock>(present), value);
                    }

                    var bitmap = new RenderTargetBitmap((int)Math.Ceiling(cell.ActualWidth),
                        (int)Math.Ceiling(cell.ActualHeight), 96, 96, PixelFormats.Pbgra32);
                    bitmap.Render(cell);
                }
            }
        }

        static void VerifyTime(TextBlock time, TimeSpan value)
        {
            Assert.Equal(value.ToString(@"hh\:mm\:ss\.fff", CultureInfo.InvariantCulture), time.Text);
            Assert.True(time.IsVisible && time.ActualWidth > 0);
        }
    });

    private static void AssertCell(MainWindow window, string element, string parent, int row, int column)
    {
        var control = Get<FrameworkElement>(window, element);
        Assert.Same(Get<Panel>(window, parent), control.Parent);
        Assert.Equal(row, Grid.GetRow(control));
        Assert.Equal(column, Grid.GetColumn(control));
    }

    private static T Get<T>(Window window, string name) => (T)window.FindName(name);
    private static T Field<T>(object target, string name) => (T)target.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(target)!;

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }

    private static void OnUiThread(Action<MainWindow> assertion)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            MainWindow? window = null;
            try
            {
                window = new MainWindow();
                window.WindowState = WindowState.Normal;
                // These are layout tests; real libmpv lifetime is covered by the native harness.
                typeof(MainWindow).GetField("_mediaPlayerInitializationTask", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(window, Task.CompletedTask);
                assertion(window);
            }
            catch (Exception error) { failure = error; }
            finally
            {
                if (window is not null)
                {
                    // Avoid writing the user's window settings, including for off-screen render tests.
                    var closing = window.GetType().GetMethod("MainWindow_Closing", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    window.Closing -= (System.ComponentModel.CancelEventHandler)closing.CreateDelegate(
                        typeof(System.ComponentModel.CancelEventHandler), window);
                    Field<PlayerFrameSearchViewModel>(window, "_playerFrameSearch").Dispose();
                    Field<KeyframeNavigationViewModel>(window, "_keyframeNavigation").Dispose();
                    Field<PlaybackViewModel>(window, "_playbackViewModel").Dispose();
                    Field<IMediaPlayerService>(window, "_mediaPlayerService").DisposeAsync().AsTask().GetAwaiter().GetResult();
                    Field<CancellationTokenSource>(window, "_mediaInputCancellation").Dispose();
                    window.Close();
                }
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(15)), "WPF layout test timed out.");
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}

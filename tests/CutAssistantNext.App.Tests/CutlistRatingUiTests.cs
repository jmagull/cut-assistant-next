using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.Tests.Services;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Media.Playback;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutlistRatingUiTests
{
    [Fact]
    public Task DialogDoesNotSelectOrSendAutomaticallyAndDisplaysSafeIdentity() => Sta(async () =>
    {
        using var fixture = new RatingFixture();
        var choices = fixture.Choices;
        Assert.Equal(6, choices.Items.Count);
        Assert.Equal(-1, choices.SelectedIndex); Assert.False(fixture.Send.IsEnabled);
        await fixture.Dialog.SendSelectedAsync();
        Assert.Equal(0, fixture.Calls);
        var identity = ((TextBlock)fixture.Dialog.FindName("IdentityText")).Text;
        Assert.Contains("Community", identity); Assert.Contains("12345", identity);
        Assert.Contains("Aufnahme.mp4.cutlist", identity); Assert.DoesNotContain(CutlistRatingTests.Fred, identity);
    });

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public Task EachExplicitChoiceCanBeSentOnlyOnce(int grade) => Sta(async () =>
    {
        using var fixture = new RatingFixture();
        fixture.Choices.SelectedIndex = grade;
        Assert.True(fixture.Send.IsEnabled);
        await fixture.Dialog.SendSelectedAsync();
        Assert.Equal(grade, fixture.Grade); Assert.Equal(1, fixture.Calls);
        Assert.True(fixture.Dialog.Submitted);
        Assert.True(fixture.Dialog.CompletedSuccessfully);
        Assert.True(fixture.Closed);
        Assert.Equal("Bewertung an den Server übermittelt.", fixture.Status.Text);
        await fixture.Dialog.SendSelectedAsync();
        Assert.Equal(1, fixture.Calls);
    });

    [Fact]
    public Task DoubleClickIsDisabledBeforeAwaitAndFailureCanReturnToWork() => Sta(async () =>
    {
        var completion = new TaskCompletionSource<CutlistRatingResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var fixture = new RatingFixture(async (_, _, _) => { entered.SetResult(); return await completion.Task; });
        fixture.Choices.SelectedIndex = 4;
        var send = fixture.Dialog.SendSelectedAsync();
        Assert.False(fixture.Send.IsEnabled);
        await entered.Task;
        await fixture.Dialog.SendSelectedAsync();
        Assert.Equal(1, fixture.Calls);
        var closing = new CancelEventArgs();
        typeof(CutlistRatingDialog).GetMethod("DialogClosing", Private)!.Invoke(fixture.Dialog, [fixture.Dialog, closing]);
        Assert.True(closing.Cancel); Assert.True(fixture.Token.IsCancellationRequested);
        completion.SetResult(new(CutlistRatingState.Unknown, "Ergebnis unklar; keine automatische Wiederholung."));
        await send;
        Assert.False(fixture.Dialog.Submitted);
        Assert.Contains("Ergebnis unklar", fixture.Status.Text);
        Assert.True(((Button)fixture.Dialog.FindName("CancelButton")).IsEnabled);
        Assert.False(fixture.Send.IsEnabled);
    });

    [Fact]
    public Task ClosingEditorWithoutSendingNeverTransmits() => Sta(() =>
    {
        using var fixture = new RatingFixture();
        fixture.Dialog.Loaded += (_, _) => fixture.Dialog.Dispatcher.BeginInvoke(() =>
        {
            fixture.Choices.SelectedIndex = 5;
            fixture.Dialog.Close();
        });
        fixture.Dialog.ShowDialog();
        Assert.True(fixture.Closed);
        Assert.False(fixture.Dialog.Submitted);
        Assert.Equal(0, fixture.Calls);
        return Task.CompletedTask;
    });

    [Fact]
    public Task ConfirmedSendWithPersistenceWarningDoesNotAutomaticallyClose() => Sta(async () =>
    {
        using var fixture = new RatingFixture((_, _, _) => Task.FromResult(new CutlistRatingResult(
            CutlistRatingState.Accepted, "Abschlussstatus konnte nicht gespeichert werden.", false)));
        fixture.Choices.SelectedIndex = 4;
        await fixture.Dialog.SendSelectedAsync();
        Assert.True(fixture.Dialog.Submitted);
        Assert.False(fixture.Dialog.CompletedSuccessfully);
        Assert.False(fixture.Closed);
        Assert.Contains("nicht gespeichert", fixture.Status.Text);
        Assert.False(fixture.Send.IsEnabled);
    });

    [Fact]
    public Task SuccessClosesActualModalEditorWithoutAnotherClick() => Sta(() =>
    {
        using var fixture = new RatingFixture();
        fixture.Dialog.Loaded += (_, _) => fixture.Dialog.Dispatcher.BeginInvoke(async () =>
        {
            fixture.Choices.SelectedIndex = 4;
            await fixture.Dialog.SendSelectedAsync();
        });
        fixture.Dialog.ShowDialog();
        Assert.True(fixture.Closed);
        Assert.True(fixture.Dialog.CompletedSuccessfully);
        Assert.Equal(1, fixture.Calls);
        return Task.CompletedTask;
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task ExplicitRatingUsesCurrentContextAndPreservesWork(bool sent) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var revision = fixture.AttachRevision();
        var before = fixture.Plan.RemoveSegments.Select(x => (x.Start, x.End)).ToArray();
        var pending = fixture.Plan.PendingStart;
        var workflow = fixture.Workflow;
        var original = workflow.Current;
        var editorCalls = 0;
        fixture.Window.RatingEditor = context =>
        {
            Assert.Same(original, context);
            editorCalls++;
            return Task.FromResult(sent);
        };
        fixture.Window.CutlistReplacementPrompt = () => throw new Exception("No replacement");
        fixture.Window.MediaReplacementPrompt = () => throw new Exception("No replacement");
        Assert.Equal(sent, await fixture.Window.RateCurrentCutlistAsync());
        Assert.Equal(1, editorCalls);
        Assert.Equal(before, fixture.Plan.RemoveSegments.Select(x => (x.Start, x.End)).ToArray());
        Assert.Equal(pending, fixture.Plan.PendingStart);
        Assert.Same(original, workflow.Current);
        Assert.False(fixture.Field<bool>("_shutdownStarted")); Assert.False(fixture.Field<bool>("_isClosed"));
        Assert.False(fixture.Field<CancellationTokenSource>("_mediaInputCancellation").IsCancellationRequested);
        Assert.True(fixture.Window.IsEnabled);
        Assert.Same(revision, fixture.Field<BatchCutJob>("_batchEditorJob"));
        Assert.Equal(sent ? "Cutlist-Bewertung gesendet." : string.Empty, fixture.Feedback.SuccessMessage);
    });

    [Theory]
    [InlineData("film")]
    [InlineData("cutlist")]
    public Task ExistingDiscardRefusalDoesNotAskForRatingOrLoseEdits(string entry) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        fixture.Window.RatingEditor = _ => throw new Exception("Existing refusal must win");
        fixture.Window.MediaReplacementPrompt = () => false;
        fixture.Window.CutlistReplacementPrompt = () => false;
        if (entry == "film") await fixture.Window.OpenMediaFileAsync(fixture.NextMovie);
        else await (Task)typeof(MainWindow).GetMethod("LoadCutlistDocument", Private)!.Invoke(fixture.Window,
            [CutlistFileReader.ReadBytes(LocalCutlistDiscoveryTests.Bytes()), TimeSpan.FromSeconds(100), null, null, false, false])!;
        Assert.Equal(TimeSpan.FromSeconds(40), fixture.Plan.PendingStart);
        Assert.Single(fixture.Plan.RemoveSegments);
        Assert.NotNull(fixture.Workflow.Current);
        Assert.Equal(string.Empty, fixture.Feedback.SuccessMessage);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task ActualLocalAndServerImportReturnWithoutAnOkDialog(bool fromServer) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var bytes = LocalCutlistDiscoveryTests.Bytes();
        var document = CutlistFileReader.ReadBytes(bytes);
        var movie = Path.Combine(Path.GetDirectoryName(fixture.NextMovie)!,
            Path.GetFileName(document.General.ApplyToFile!) ?? "Original.mp4");
        var analysis = new MediaAnalysisResult("mov,mp4", null, document.General.OriginalFileSizeBytes,
            TimeSpan.FromSeconds(100),
            [new(0, "h264", null, 720, 576, null, null, document.General.FramesPerSecond ?? 25, "progressive")], []);
        var media = fixture.Field<MainWindowViewModel>("_viewModel");
        await media.ApplyProbedMediaAsync(movie, analysis, CancellationToken.None);
        var originalStatus = media.StatusMessage;
        fixture.Window.CutlistReplacementPrompt = () => true;
        fixture.Window.RatingEditor = _ => throw new Exception("No automatic editor");

        if (fromServer)
            await (Task)typeof(MainWindow).GetMethod("LoadCutlistDocument", Private)!.Invoke(fixture.Window,
                [document, analysis.Duration!.Value, null, CutlistRatingTests.Source("777"), false, true])!;
        else
        {
            var local = Path.Combine(Path.GetDirectoryName(fixture.NextMovie)!, "Feedback.cutlist");
            File.WriteAllBytes(local, bytes);
            await (Task)typeof(MainWindow).GetMethod("LoadCutlistFromFile", Private)!.Invoke(fixture.Window,
                [local, analysis.Duration!.Value, true])!;
            Assert.Equal(local, fixture.Field<string>("_lastSavedCutlistFilePath"));
        }

        Assert.Equal("Cutlist geladen.", fixture.Feedback.SuccessMessage);
        Assert.Equal(originalStatus, media.StatusMessage);
        Assert.False(media.HasError);
        Assert.Null(fixture.Plan.PendingStart);
        Assert.True(fixture.Window.IsEnabled);
        var rateButton = (Button)fixture.Window.FindName("RateCurrentCutlistButton");
        if (fromServer) await Until(() => rateButton.Visibility == Visibility.Visible);
        else Assert.Equal(Visibility.Collapsed, rateButton.Visibility);
    });

    [Fact]
    public Task ExplicitRatingBlocksConcurrentCloseFilmInputAndDoubleAction() => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var decision = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var questions = 0;
        fixture.Window.MediaReplacementPrompt = () => true;
        fixture.Window.RatingEditor = _ => { questions++; entered.SetResult(); return decision.Task; };
        var opening = fixture.Window.RateCurrentCutlistAsync();
        await entered.Task;
        Assert.False(await fixture.Window.RateCurrentCutlistAsync());
        await fixture.Window.OpenMediaFileAsync(fixture.NextMovie);
        var close = new CancelEventArgs();
        typeof(MainWindow).GetMethod("MainWindow_Closing", Private)!.Invoke(fixture.Window, [fixture.Window, close]);
        Assert.True(close.Cancel); Assert.False(fixture.Field<bool>("_shutdownStarted"));
        decision.SetResult(false);
        await opening;
        Assert.Equal(1, questions); Assert.True(fixture.Window.IsEnabled);
        Assert.NotNull(fixture.Workflow.Current);
    });

    [Fact]
    public Task UnratedCutlistDoesNotPreventActualApplicationShutdown() => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        fixture.AttachRevision();
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        fixture.Window.Closed += (_, _) => closed.TrySetResult();
        fixture.Window.MediaReplacementPrompt = () => true;
        var editorCalls = 0;
        fixture.Window.RatingEditor = _ => { editorCalls++; return Task.FromResult(true); };
        fixture.Window.Close();
        await closed.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(0, editorCalls);
        Assert.True(fixture.Field<bool>("_shutdownStarted"));
        Assert.True(fixture.Field<bool>("_isClosed"));
        Assert.True(fixture.Field<bool>("_allowClose"));
        Assert.Null(fixture.Field<BatchCutJob?>("_batchEditorJob"));
    });

    [Fact]
    public Task RenderRatingDialogForVisualReview() => Sta(async () =>
    {
        using var fixture = new RatingFixture();
        var directory = Path.Combine(FindWorktree(), ".build", "rating-dialog-visual");
        Directory.CreateDirectory(directory);
        fixture.Dialog.Show();
        await Dispatcher.Yield(DispatcherPriority.Render);
        var content = (FrameworkElement)fixture.Dialog.Content;
        content.UpdateLayout();
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(content.ActualWidth), (int)Math.Ceiling(content.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        var drawing = new DrawingVisual();
        using (var dc = drawing.RenderOpen())
        {
            var rect = new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight);
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(244, 246, 248)), null, rect);
            dc.DrawRectangle(new VisualBrush(content), null, rect);
        }
        bitmap.Render(drawing);
        using var file = File.Create(Path.Combine(directory, "rating-dialog.png"));
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap)); encoder.Save(file);
    });

    private static string FindWorktree()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CutAssistantNext.sln"))) directory = directory.Parent;
        return directory?.FullName ?? throw new DirectoryNotFoundException();
    }
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class RatingFixture : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "can-rating-dialog-" + Guid.NewGuid().ToString("N"));
        internal CutlistRatingDialog Dialog { get; }
        internal int Calls { get; private set; }
        internal int Grade { get; private set; }
        internal CancellationToken Token { get; private set; }
        internal bool Closed { get; private set; }
        internal ListBox Choices => (ListBox)Dialog.FindName("RatingChoices");
        internal Button Send => (Button)Dialog.FindName("SendButton");
        internal TextBlock Status => (TextBlock)Dialog.FindName("StatusText");
        internal RatingFixture(Func<CutlistRatingSource, int, CancellationToken, Task<CutlistRatingResult>>? send = null)
        {
            var service = new CutlistRatingService(new CutlistRatingSettingsStore(Path.Combine(_root, "ratings.json")), (s, r, t) =>
            {
                Calls++; Grade = r; Token = t;
                return send?.Invoke(s, r, t) ?? Task.FromResult(new CutlistRatingResult(CutlistRatingState.Accepted, "Bewertung an den Server übermittelt."));
            });
            Dialog = new(new(CutlistRatingTests.Source(), "Aufnahme.mp4"), service);
            Dialog.Closed += (_, _) => Closed = true;
        }
        public void Dispose() { if (!Closed) Dialog.Close(); if (Directory.Exists(_root)) Directory.Delete(_root, true); }
    }

    private sealed class WindowFixture : IAsyncDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "can-rating-main-" + Guid.NewGuid().ToString("N"));
        internal MainWindow Window { get; } = new();
        internal CutlistFeedbackBanner Feedback => (CutlistFeedbackBanner)Window.FindName("CutlistFeedback");
        internal CutPlanViewModel Plan => Field<CutPlanViewModel>("_cutPlanViewModel");
        internal CutlistRatingWorkflow Workflow { get; }
        internal string NextMovie => Path.Combine(_root, "Next.mp4");
        internal WindowFixture()
        {
            Directory.CreateDirectory(_root); File.WriteAllBytes(NextMovie, [1]);
            typeof(MainWindow).GetField("_windowSettingsStore", Private)!.SetValue(Window,
                new WindowSettingsStore(Path.Combine(_root, "window.json")));
            Workflow = new(new CutlistRatingSettingsStore(Path.Combine(_root, "ratings.json")));
            Workflow.Use(CutlistRatingTests.Source(), "Original.mp4", "Ich", "Community");
            typeof(MainWindow).GetField("_cutlistRatings", Private)!.SetValue(Window, Workflow);
            Plan.Initialize(TimeSpan.FromSeconds(100));
            Plan.SetStart(TimeSpan.FromSeconds(10)); Plan.SetEnd(TimeSpan.FromSeconds(20)); Plan.SetStart(TimeSpan.FromSeconds(40));
        }
        internal T Field<T>(string name) => (T)typeof(MainWindow).GetField(name, Private)!.GetValue(Window)!;
        internal BatchCutJob AttachRevision()
        {
            var job = new BatchCutJob(CutEngineKind.OtrCan,
                new CutRequest(NextMovie, Path.Combine(_root, "output.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]));
            typeof(MainWindow).GetField("_batchEditorJob", Private)!.SetValue(Window, job);
            return job;
        }
        public async ValueTask DisposeAsync()
        {
            if (Field<bool>("_allowClose")) { Directory.Delete(_root, true); return; }
            Window.Closing -= (CancelEventHandler)typeof(MainWindow).GetMethod("MainWindow_Closing", Private)!
                .CreateDelegate(typeof(CancelEventHandler), Window);
            Field<PlayerFrameSearchViewModel>("_playerFrameSearch").Dispose();
            Field<KeyframeNavigationViewModel>("_keyframeNavigation").Dispose();
            Field<PlaybackViewModel>("_playbackViewModel").Dispose();
            await Field<IMediaPlayerService>("_mediaPlayerService").DisposeAsync();
            Field<CancellationTokenSource>("_mediaInputCancellation").Dispose();
            Window.Close(); Directory.Delete(_root, true);
        }
    }
    private static async Task Until(Func<bool> done)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        while (!done()) await Task.Delay(10, timeout.Token);
    }
    private static Task Sta(Func<Task> action)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
            dispatcher.InvokeAsync(async () =>
            {
                try { await action(); completion.SetResult(); }
                catch (Exception error) { completion.SetException(error); }
                finally { dispatcher.InvokeShutdown(); }
            });
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); return completion.Task;
    }
}

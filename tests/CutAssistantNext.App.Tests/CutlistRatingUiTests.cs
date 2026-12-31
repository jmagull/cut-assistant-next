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
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Media.Analysis;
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

    public static IEnumerable<object[]> A6LoadCases()
    {
        foreach (var path in new[] { "local", "search-local", "server" })
        {
            foreach (var sourceRate in new[] { 25, 50 })
            foreach (var directSize in new[] { false, true })
            foreach (var autoRate in new[] { false, true })
                yield return [path, sourceRate, sourceRate == 25 ? 50 : 25, true, directSize, autoRate, ""];

            foreach (var automatic in new[] { false, true })
            {
                yield return [path, 25, 25, true, automatic, !automatic, ""]; // only size differs
                yield return [path, 25, 50, false, !automatic, automatic, ""]; // quality and FPS differ
                yield return [path, 25, 25, false, automatic, automatic, ".HD.mp4"]; // quality only
                yield return [path, 25, 25, false, automatic, automatic, ".HQ.avi"]; // container only
                yield return [path, 25, 25, false, automatic, automatic, ".HD.avi"]; // quality and container
            }
            yield return [path, 25, 25, false, true, true, ""];
        }
    }

    [Theory]
    [MemberData(nameof(A6LoadCases))]
    public Task Build79A6LocalAndServerImportHonorsIndependentPreferences(string path, int sourceRate, int targetRate,
        bool sizeMismatch, bool directSize, bool autoRate, string targetSuffix) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, source, target, media) = await PrepareA6Import(fixture, sourceRate, targetRate, sizeMismatch,
            directSize, autoRate, targetSuffix: targetSuffix);
        var prompts = new List<string>();
        var replacementCalls = 0;
        var errors = new List<string>();
        fixture.Window.CutlistCompatibilityPrompt = (title, _) => { prompts.Add(title); return true; };
        fixture.Window.CutlistReplacementPrompt = () => { replacementCalls++; return true; };
        fixture.Window.CutlistImportError = errors.Add;

        var server = path == "server";
        var match = CutlistRecordingIdentity.Compare(target, source);
        var alternative = CutlistRecordingIdentity.IsAlternative(match);
        if (path != "local")
        {
            var context = new CutlistMediaContext(fixture.Field<MainWindowViewModel>("_viewModel").FilePath, media,
                fixture.Field<int>("_cutlistMediaGeneration"));
            var row = server
                ? CutlistResultRow.FromServer(new() { Id = "12345", CutlistFileName = source + ".cutlist", Author = "Community" },
                    "https://example.test/", match)
                : CutlistResultRow.FromLocal(new LocalCutlistCandidate(local, bytes), context);
            Assert.True(row.CanLoad);
            await fixture.Window.LoadSelectedCutlistAsync(row, context, media.Duration!.Value, (_, _, _) => Task.FromResult(bytes),
                CancellationToken.None);
        }
        else await (Task)typeof(MainWindow).GetMethod("LoadCutlistFromFile", Private)!.Invoke(fixture.Window,
            [local, media.Duration!.Value, true])!;

        Assert.Empty(errors);
        var rateMismatch = sourceRate != targetRate;
        var expectedPrompts = new List<string>();
        if (alternative && !directSize) expectedPrompts.Add("Alternative Cutlist");
        if (sizeMismatch && !directSize) expectedPrompts.Add("Cutlist laden");
        if (rateMismatch && !autoRate) expectedPrompts.Add("Cutlist umrechnen");
        Assert.Equal(expectedPrompts, prompts);
        Assert.Equal(1, replacementCalls);
        Assert.Null(fixture.Plan.PendingStart);
        var keep = Assert.Single(CutlistKeepSegmentBuilder.Build(fixture.Plan.CreateCutPlanSnapshot()));
        Assert.Equal(sourceRate == 50 && targetRate == 25 ? 10.00 : sourceRate == 50 ? 10.02 : 10.04, keep.Start.TotalSeconds, 6);
        Assert.Equal(4d, keep.Duration.TotalSeconds, 6);
        Assert.Equal(sizeMismatch, fixture.Feedback.NoticeMessage.Contains(CutlistFeedbackBanner.FileSizeMismatchMessage));
        Assert.Equal(CutlistRecordingIdentity.ChangesQuality(match), fixture.Feedback.NoticeMessage.Contains("anderen Aufnahmequalität"));
        Assert.Equal(match is CutlistRecordingMatch.AlternativeContainer or CutlistRecordingMatch.AlternativeQualityAndContainer,
            fixture.Feedback.NoticeMessage.Contains("anderen Containerformat"));
        Assert.Equal(rateMismatch ? "Cutlist umgerechnet und geladen." : sizeMismatch ? "" : "Cutlist geladen.", fixture.Feedback.SuccessMessage);
        Assert.Equal(Visibility.Visible, fixture.Feedback.Visibility);
        Assert.Equal(bytes, File.ReadAllBytes(local));
        var work = fixture.Field<CutlistWorkState>("_cutlistWork");
        if (!server && (sizeMismatch || rateMismatch || alternative)) Assert.Equal(local, work.ProtectedLocalPath);
        Assert.Equal(server || rateMismatch ? null : local, fixture.Field<string?>("_lastSavedCutlistFilePath"));
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task Build79A6AutomaticPreferencesDoNotBypassSearchResultIdentity(bool server) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, source, target, media) = await PrepareA6Import(fixture, 25, 50, true, true, true);
        var context = new CutlistMediaContext(fixture.Field<MainWindowViewModel>("_viewModel").FilePath, media,
            fixture.Field<int>("_cutlistMediaGeneration"));
        var row = server
            ? CutlistResultRow.FromServer(new() { Id = "12345", CutlistFileName = source + ".cutlist" },
                "https://example.test/", CutlistRecordingIdentity.Compare(target, source))
            : CutlistResultRow.FromLocal(new LocalCutlistCandidate(local, bytes), context);
        var changed = System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(bytes)
            .Replace("ApplyToFile=" + source, "ApplyToFile=Andere_" + source, StringComparison.Ordinal));
        if (!server) File.WriteAllBytes(local, changed);
        fixture.Window.CutlistCompatibilityPrompt = (_, _) => throw new InvalidOperationException("Unexpected prompt");
        fixture.Window.CutlistReplacementPrompt = () => throw new InvalidOperationException("Unexpected replacement");
        var before = fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray();
        var pending = fixture.Plan.PendingStart;
        var error = await Record.ExceptionAsync(() => fixture.Window.LoadSelectedCutlistAsync(
            row, context, media.Duration!.Value, (_, _, _) => Task.FromResult(changed), CancellationToken.None));
        if (server) Assert.IsType<InvalidDataException>(error);
        else Assert.IsType<IOException>(error);
        Assert.Equal(before, fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray());
        Assert.Equal(pending, fixture.Plan.PendingStart);
        Assert.Equal(string.Empty, fixture.Feedback.SuccessMessage);
        Assert.Equal(server ? bytes : changed, File.ReadAllBytes(local));
    });

    [Theory]
    [InlineData("Cutlist laden")]
    [InlineData("Cutlist umrechnen")]
    [InlineData("Cutlist als Vorlage laden")]
    [InlineData("Alternative Cutlist")]
    [InlineData("Schnittarbeit ersetzen")]
    [InlineData("unsupported")]
    [InlineData("same quality")]
    [InlineData("unverified frames")]
    public Task Build79A6RefusalAndValidationKeepCurrentWorkAndOriginal(string rejection) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, _, _, media) = await PrepareA6Import(fixture, rejection == "unsupported" ? 30 : 25, 50, true,
            rejection is not ("Cutlist laden" or "Alternative Cutlist"), rejection != "Cutlist umrechnen",
            sameQuality: rejection == "same quality", differentSource: rejection == "Cutlist als Vorlage laden");
        var errors = new List<string>();
        fixture.Window.CutlistImportError = errors.Add;
        fixture.Window.CutlistCompatibilityPrompt = (title, _) => title != rejection;
        fixture.Window.CutlistReplacementPrompt = () => rejection != "Schnittarbeit ersetzen";
        if (rejection == "unverified frames") fixture.Window.CutlistConversionFrameRunner = new A6FrameGrid(50, empty: true);
        var before = fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray();
        var pending = fixture.Plan.PendingStart;
        await (Task)typeof(MainWindow).GetMethod("LoadCutlistFromFile", Private)!.Invoke(fixture.Window,
            [local, media.Duration!.Value, true])!;
        if (rejection is "unsupported" or "same quality" or "unverified frames") Assert.Single(errors);
        else Assert.Empty(errors);
        Assert.Equal(before, fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray());
        Assert.Equal(pending, fixture.Plan.PendingStart);
        Assert.Equal(string.Empty, fixture.Feedback.SuccessMessage);
        Assert.Equal(string.Empty, fixture.Feedback.NoticeMessage);
        Assert.Equal(bytes, File.ReadAllBytes(local));
    });

    [Theory]
    [InlineData(25, 50, false, false, "server")]
    [InlineData(25, 50, true, false, "server")]
    [InlineData(25, 50, false, true, "server")]
    [InlineData(25, 50, true, true, "server")]
    [InlineData(50, 25, true, true, "server")]
    [InlineData(25, 25, true, true, "server")]
    [InlineData(25, 25, false, false, "server")]
    [InlineData(25, 50, false, false, "local")]
    [InlineData(25, 50, true, false, "local")]
    [InlineData(25, 50, false, true, "local")]
    [InlineData(25, 50, true, true, "local")]
    [InlineData(50, 25, true, true, "local")]
    [InlineData(25, 25, true, true, "local")]
    [InlineData(25, 25, false, false, "local")]
    [InlineData(25, 50, true, true, "picker")]
    [InlineData(25, 25, true, true, "picker")]
    [InlineData(25, 50, false, false, "picker")]
    public Task Build79ClusterBTemplatesUseA6PreferencesAndKeepForeignProvenance(int sourceRate, int targetRate,
        bool directSize, bool autoRate, string path) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, source, target, media) = await PrepareA6Import(fixture, sourceRate, targetRate, true,
            directSize, autoRate, sourceSuffix: sourceRate == 50 ? "_user2338227.HD.mp4" : "_user2338227.HQk.mp4",
            targetSuffix: targetRate == 50 ? "_user1230331.HD.mp4" : "_user1230331.HQk.mp4");
        var prompts = new List<string>();
        var errors = new List<string>();
        fixture.Window.CutlistCompatibilityPrompt = (title, _) => { prompts.Add(title); return true; };
        fixture.Window.CutlistReplacementPrompt = () => true;
        fixture.Window.CutlistImportError = errors.Add;
        var context = new CutlistMediaContext(fixture.Field<MainWindowViewModel>("_viewModel").FilePath, media,
            fixture.Field<int>("_cutlistMediaGeneration"));
        if (path == "picker")
            await (Task)typeof(MainWindow).GetMethod("LoadCutlistFromFile", Private)!.Invoke(fixture.Window,
                [local, media.Duration!.Value, true])!;
        else
        {
            var row = path == "server"
                ? CutlistResultRow.FromServer(new() { Id = "12345", CutlistFileName = source + ".cutlist", Author = "Community" },
                    CutlistRatingTests.Source().PersonalServerUrl, CutlistRecordingIdentity.CompareSearchCandidate(target, source))
                : CutlistResultRow.FromLocal(new LocalCutlistCandidate(local, bytes), context);
            Assert.True(row.IsAlternative);
            Assert.True(row.CanLoad);
            await fixture.Window.LoadSelectedCutlistAsync(row, context, media.Duration!.Value,
                (_, _, _) => path == "server" ? Task.FromResult(bytes) : throw new InvalidOperationException(), CancellationToken.None);
        }
        Assert.Empty(errors);
        var expected = new List<string>();
        if (!directSize) { expected.Add("Alternative Cutlist"); expected.Add("Cutlist laden"); }
        if (sourceRate != targetRate && !autoRate) expected.Add("Cutlist umrechnen");
        Assert.Equal(expected, prompts);
        Assert.Contains("Vorlage", fixture.Feedback.NoticeMessage);
        Assert.Contains("Zeitachse", fixture.Feedback.NoticeMessage);
        Assert.Contains("manuell", fixture.Feedback.NoticeMessage);
        Assert.Contains(CutlistFeedbackBanner.FileSizeMismatchMessage, fixture.Feedback.NoticeMessage);
        var plan = fixture.Plan.CreateCutPlanSnapshot();
        var keep = Assert.Single(CutlistKeepSegmentBuilder.Build(plan));
        Assert.Equal(sourceRate == 50 && targetRate == 25 ? 10.00 : sourceRate == 50 ? 10.02 : 10.04, keep.Start.TotalSeconds, 6);
        var work = fixture.Field<CutlistWorkState>("_cutlistWork");
        Assert.False(work.CanClaimOwn(plan));
        Assert.NotNull(work.ForeignOrigin);
        Assert.Null(fixture.Field<string?>("_lastSavedCutlistFilePath"));
        Assert.Equal(bytes, File.ReadAllBytes(local));
        if (path == "server")
        {
            Assert.Equal(source + ".cutlist", fixture.Workflow.Current!.Source.Name);
            Assert.Equal(context.FilePath, fixture.Workflow.Current.MediaPath);
        }
        else
        {
            Assert.Equal(local, work.ProtectedLocalPath);
            Assert.Equal(source, work.ImportedDocument!.General.ApplyToFile);
            Assert.Null(fixture.Workflow.Current);
        }
        Assert.Equal(target, Path.GetFileName(fixture.Field<MainWindowViewModel>("_viewModel").FilePath));
    });

    [Fact]
    public Task Build79ClusterBLocalTemplateCanBeDeclinedWithAskPreference() => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, _, _, media) = await PrepareA6Import(fixture, 25, 25, false, false, true,
            sourceSuffix: "_user2338227.HQk.mp4", targetSuffix: "_user1230331.HQk.mp4");
        var prompts = new List<string>();
        fixture.Window.CutlistCompatibilityPrompt = (title, _) => { prompts.Add(title); return false; };
        fixture.Window.CutlistReplacementPrompt = () => throw new InvalidOperationException("Unexpected replacement");
        var before = fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray();
        var pending = fixture.Plan.PendingStart;
        await (Task)typeof(MainWindow).GetMethod("LoadCutlistFromFile", Private)!.Invoke(fixture.Window,
            [local, media.Duration!.Value, true])!;
        Assert.Equal(new[] { "Alternative Cutlist" }, prompts);
        Assert.Equal(before, fixture.Plan.RemoveSegments.Select(segment => (segment.Start, segment.End)).ToArray());
        Assert.Equal(pending, fixture.Plan.PendingStart);
        Assert.Equal(bytes, File.ReadAllBytes(local));
    });

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public Task CutlistEditorialButtonRetainsOwnDocumentAfterRangeChanges(bool server, bool own) => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, source, _, media) = await PrepareA6Import(fixture, 25, 25, false, true, true, sameQuality: true);
        var history = new CutlistUploadHistory(Path.Combine(Path.GetDirectoryName(local)!, "history"));
        typeof(MainWindow).GetField("_cutlistUploadHistory", Private)!.SetValue(fixture.Window, history);
        var document = CutlistFileReader.ReadBytes(bytes);
        if (own) history.RememberOwn(document);
        var button = (Button)fixture.Window.FindName("GenerateCutlistButton");
        Assert.Equal("Cutlist erzeugen", button.Content);
        fixture.Window.CutlistReplacementPrompt = () => true;
        fixture.Window.CutlistCompatibilityPrompt = (_, _) => throw new InvalidOperationException("Unexpected warning");
        fixture.Window.CutlistImportError = message => throw new InvalidOperationException(message);
        var context = new CutlistMediaContext(fixture.Field<MainWindowViewModel>("_viewModel").FilePath, media,
            fixture.Field<int>("_cutlistMediaGeneration"));
        var row = server
            ? CutlistResultRow.FromServer(new() { Id = "12345", CutlistFileName = source + ".cutlist", Author = "Community" },
                CutlistRatingTests.Source().PersonalServerUrl, CutlistRecordingMatch.Exact)
            : CutlistResultRow.FromLocal(new LocalCutlistCandidate(local, bytes), context);
        await fixture.Window.LoadSelectedCutlistAsync(row, context, media.Duration!.Value,
            (_, _, _) => Task.FromResult(bytes), CancellationToken.None);
        var expected = own ? "Cutlist bearbeiten" : "Cutlist erzeugen";
        Assert.Equal(expected, button.Content);
        var scope = CutlistUploadHistory.ServerScope(CutlistRatingTests.Source().PersonalServerUrl);
        Assert.Equal(own && server, history.WasUploaded(history.CreateUpload(local, document, scope)));

        var changed = new CutPlan(TimeSpan.FromSeconds(100));
        changed.Add(new(TimeSpan.Zero, TimeSpan.FromSeconds(10)));
        changed.Add(new(TimeSpan.FromSeconds(14), TimeSpan.FromSeconds(100)));
        fixture.Plan.LoadCutPlan(changed); // moved edge
        Assert.Equal(expected, button.Content);
        var added = new CutPlan(TimeSpan.FromSeconds(100));
        added.Add(new(TimeSpan.Zero, TimeSpan.FromSeconds(10)));
        added.Add(new(TimeSpan.FromSeconds(11), TimeSpan.FromSeconds(12)));
        added.Add(new(TimeSpan.FromSeconds(14), TimeSpan.FromSeconds(100)));
        fixture.Plan.LoadCutPlan(added); // added removal
        Assert.Equal(expected, button.Content);
        fixture.Plan.LoadCutPlan(new CutPlan(TimeSpan.FromSeconds(100))); // removed all removals
        Assert.Equal(expected, button.Content);
        Assert.Equal(bytes, File.ReadAllBytes(local));
        if (own)
        {
            var work = fixture.Field<CutlistWorkState>("_cutlistWork");
            Assert.Equal(document.Info.UserComment, work.ImportedDocument!.Info.UserComment);
            Assert.Equal(server, work.EditableServerBytes is not null);
        }
    });

    [Fact]
    public Task NormalizedOwnServerCutlistRetainsEditableButtonAndOriginAfterRangeChange() => Sta(async () =>
    {
        await using var fixture = new WindowFixture();
        var (bytes, local, source, _, media) = await PrepareA6Import(fixture, 25, 25, false, true, true, sameQuality: true);
        var localText = System.Text.Encoding.UTF8.GetString(bytes).Replace("[General]",
            "[General]\nIntendedCutApplicationOptions=--copy-audio-packets");
        File.WriteAllText(local, localText);
        var original = CutlistFileReader.Read(local);
        var remoteBytes = System.Text.Encoding.UTF8.GetBytes(localText.Replace("IntendedCutApplicationOptions=--copy-audio-packets", "") +
            "\n[Meta]\nCutlistId=12345\n");
        var remote = CutlistFileReader.ReadBytes(remoteBytes);
        var directory = Path.Combine(Path.GetDirectoryName(local)!, "history");
        var history = new CutlistUploadHistory(directory);
        var origin = new string('A', 64);
        var server = CutlistRatingTests.Source();
        var scope = CutlistUploadHistory.ServerScope(server.PersonalServerUrl);
        history.RememberOwn(original);
        Assert.True(history.RememberForeignOrigin(original, origin));
        history.RememberUploaded(history.CreateUpload(local, original, scope));
        typeof(MainWindow).GetField("_cutlistUploadHistory", Private)!.SetValue(fixture.Window, new CutlistUploadHistory(directory));
        fixture.Window.CutlistReplacementPrompt = () => true;
        fixture.Window.CutlistCompatibilityPrompt = (_, _) => throw new InvalidOperationException("Unexpected warning");
        fixture.Window.CutlistImportError = message => throw new InvalidOperationException(message);
        var context = new CutlistMediaContext(fixture.Field<MainWindowViewModel>("_viewModel").FilePath, media,
            fixture.Field<int>("_cutlistMediaGeneration"));
        var row = CutlistResultRow.FromServer(new() { Id = "12345", CutlistFileName = source + ".cutlist", Author = "Community" },
            server.PersonalServerUrl, CutlistRecordingMatch.Exact);
        await fixture.Window.LoadSelectedCutlistAsync(row, context, media.Duration!.Value,
            (_, _, _) => Task.FromResult(remoteBytes), CancellationToken.None);
        var button = (Button)fixture.Window.FindName("GenerateCutlistButton");
        Assert.Equal("Cutlist bearbeiten", button.Content);
        var work = fixture.Field<CutlistWorkState>("_cutlistWork");
        Assert.NotNull(work.EditableServerBytes);
        Assert.True(history.IsOwn(remote));
        Assert.Equal(origin, history.ReadForeignOrigin(remote));
        Assert.True(history.TryReadOwnServerPublication(server, remote, out var stored));
        Assert.Equal(origin, stored);
        var changed = new CutPlan(TimeSpan.FromSeconds(100));
        changed.Add(new(TimeSpan.Zero, TimeSpan.FromSeconds(10)));
        changed.Add(new(TimeSpan.FromSeconds(14), TimeSpan.FromSeconds(100)));
        fixture.Plan.LoadCutPlan(changed);
        Assert.Equal("Cutlist bearbeiten", button.Content);
        Assert.Equal(localText, File.ReadAllText(local));
    });

    private static async Task<(byte[] Bytes, string Local, string Source, string Target, MediaAnalysisResult Media)>
        PrepareA6Import(WindowFixture fixture, int sourceRate, int targetRate, bool sizeMismatch,
            bool directSize, bool autoRate, bool sameQuality = false, string targetSuffix = "", bool differentSource = false,
            string sourceSuffix = "")
    {
        const string stem = "High_Potential__Elf_Minuten_S02E03_26.12.07_20-10_sf2_50_TVOON_DE";
        var source = stem + (sourceSuffix.Length > 0 ? sourceSuffix : sourceRate == 50 ? ".HD.mp4" : ".HQ.mp4");
        var target = sameQuality ? source : (differentSource ? "Andere_" : "") + stem +
            (targetSuffix.Length > 0 ? targetSuffix : targetRate == 50 ? ".HD.mp4" : ".HQ.mp4");
        var root = Path.GetDirectoryName(fixture.NextMovie)!;
        var local = Path.Combine(root, source + ".cutlist");
        var bytes = System.Text.Encoding.UTF8.GetBytes($"""
            [General]
            ApplyToFile={source}
            OriginalFileSizeBytes={(sizeMismatch ? 800 : 1000)}
            FramesPerSecond={sourceRate}
            NoOfCuts=1
            [Cut0]
            Start={(sourceRate == 50 ? "10.02" : "10.04")}
            Duration=4.0
            [Info]
            Author=Community
            RatingByAuthor=5
            """);
        File.WriteAllBytes(local, bytes);
        var store = new CutlistSettingsStore(Path.Combine(root, "cutlist-settings.json"));
        store.Save(new CutlistSettings
        {
            DefaultAuthor = "Ich",
            FileSizeLoad = directSize ? CutlistFileSizeLoadPreference.LoadDirectly : CutlistFileSizeLoadPreference.Ask,
            FrameRateLoad = autoRate ? CutlistFrameRateLoadPreference.ConvertAndLoad : CutlistFrameRateLoadPreference.Ask
        });
        fixture.Window.CutlistImportSettingsStore = new CutlistSettingsStore(Path.Combine(root, "cutlist-settings.json"));
        fixture.Window.CutlistConversionFrameRunner = new A6FrameGrid(targetRate);
        var media = new MediaAnalysisResult("mov,mp4", null, 1000, TimeSpan.FromSeconds(100),
            [new(0, "h264", null, 720, 576, null, null, targetRate, "progressive")], []) { StartTimeSeconds = 0 };
        await fixture.Field<MainWindowViewModel>("_viewModel").ApplyProbedMediaAsync(Path.Combine(root, target), media, CancellationToken.None);
        return (bytes, local, source, target, media);
    }

    private sealed class A6FrameGrid(int fps, bool empty = false) : IFrameAnalysisRunner
    {
        public Task<VideoFrameWindow> RunAsync(string path, int stream, TimeSpan start, TimeSpan end,
            CancellationToken cancellationToken = default)
        {
            var first = Math.Max(0, (int)Math.Floor(start.TotalSeconds * fps));
            var last = (int)Math.Ceiling(end.TotalSeconds * fps);
            var frames = empty ? [] : Enumerable.Range(first, last - first + 1)
                .Select((n, i) => new VideoFrameInfo(i, n * (1000 / fps), null, null, 1000 / fps, null, null)).ToArray();
            return Task.FromResult(new VideoFrameWindow(stream, new(1, 1000), 0, 0, frames));
        }
    }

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

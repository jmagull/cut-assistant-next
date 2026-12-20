using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Logging;

namespace CutAssistantNext.App.Tests.ViewModels;

public sealed partial class CutReviewViewModelTests
{
    [Theory]
    [InlineData("close")]
    [InlineData("escape")]
    [InlineData("title-bar")]
    [InlineData("enter")]
    [InlineData("approve")]
    [InlineData("double-approve")]
    [InlineData("load-failure")]
    [InlineData("player-error")]
    [InlineData("dispose-failure")]
    [InlineData("stale")]
    [InlineData("cancel-during-disposal")]
    [InlineData("switch-context")]
    public async Task ExplicitApprovalUsesOnlyTheOpenedResultAndClosesItsOwnCompanion(string scenario)
    {
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            dispatcher.BeginInvoke(async () =>
            {
                try { await VerifyApprovalAsync(scenario); finished.SetResult(); }
                catch (Exception error) { finished.SetException(error); }
                finally { dispatcher.InvokeShutdown(); }
            });
            Dispatcher.Run();
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await finished.Task.WaitAsync(TimeSpan.FromSeconds(30));
    }

    private static async Task VerifyApprovalAsync(string scenario)
    {
        var root = Directory.CreateTempSubdirectory("can-review-approval-ui-").FullName;
        var owner = new Window { Width = 250, Height = 150, ShowInTaskbar = false };
        owner.Show();
        var batch = new Window { Width = 250, Height = 150, ShowInTaskbar = false, Owner = owner };
        var firstPath = Path.Combine(root, "first.mp4");
        var secondPath = Path.Combine(root, "second.mp4");
        await File.WriteAllTextAsync(firstPath, "first");
        await File.WriteAllTextAsync(secondPath, "second");
        async Task<CutCompletionViewModel> Make(string path)
        {
            var result = CutResult.Planned(path, [new(TimeSpan.Zero, TimeSpan.FromSeconds(4))]);
            return new(result, reviewIdentity: await CutReviewOutput.CaptureAsync(result, path));
        }
        var first = await Make(firstPath);
        var second = await Make(secondPath);
        var firstDialog = new CutCompletionDialog(first, "", new WindowSettingsStore(Path.Combine(root, "first.json")))
            { Owner = owner, ShowInTaskbar = false };
        var secondDialog = new CutCompletionDialog(second, "", new WindowSettingsStore(Path.Combine(root, "second.json")))
            { Owner = owner, ShowInTaskbar = false };
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var player = new Player
        {
            SeekException = scenario == "load-failure" ? new IOException("Prüfstellenfehler") : null,
            Disposal = scenario == "cancel-during-disposal" ? release.Task :
                scenario == "dispose-failure" ? Task.FromException(new IOException("Playerfehler")) : Task.CompletedTask
        };
        CutReviewWindow? opened = null;
        var controller = new CutReviewController(owner, NullAppLogger.Instance, () =>
        {
            opened = new CutReviewWindow(player) { ShowInTaskbar = false };
            typeof(GeometryWindow).GetProperty("CustomGeometryStore", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(opened, new WindowSettingsStore(Path.Combine(root, "player.json")));
            return opened;
        });
        var firstCommits = 0;
        var secondCommits = 0;
        var current = true;
        string? failure = null;
        try
        {
            batch.Show();
            firstDialog.Show();
            secondDialog.Show();
            var firstContext = new CutReviewContext(first, owner, firstDialog, () => current,
                () => { firstCommits++; return true; }, reportError: error => failure = error);
            var secondContext = new CutReviewContext(second, batch, secondDialog, () => true,
                () => { secondCommits++; return true; }, reportError: error => failure = error);
            await controller.ReviewAsync(firstContext, 0);
            var window = Assert.IsType<CutReviewWindow>(opened);
            var approve = Assert.IsType<Button>(window.FindName("ApproveButton"));
            var close = Assert.IsType<Button>(window.FindName("CloseButton"));
            Assert.Equal("Schließen und freigeben", approve.Content);
            Assert.False(approve.IsDefault);
            Assert.False(approve.Focusable);
            Assert.False(approve.IsTabStop);
            Assert.False(first.IsPersonallyApproved);
            Assert.True(firstDialog.IsVisible);
            if (scenario == "switch-context") await controller.ReviewAsync(secondContext, 0);
            if (scenario == "player-error") { player.Fail("Dekodierfehler"); await Dispatcher.Yield(); }
            if (scenario is "load-failure" or "player-error") Assert.False(approve.IsEnabled);
            else Assert.True(approve.IsEnabled);

            var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            window.Closed += (_, _) => closed.TrySetResult();
            void KeyPress(Key key)
            {
                var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window)!, Environment.TickCount, key)
                { RoutedEvent = Keyboard.PreviewKeyDownEvent };
                window.RaiseEvent(args);
            }
            if (scenario == "escape") KeyPress(Key.Escape);
            else if (scenario == "title-bar") window.Close();
            else if (scenario == "enter")
            {
                KeyPress(Key.Enter);
                Assert.False(first.IsPersonallyApproved);
                Assert.True(window.IsVisible);
                close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else if (scenario is "close" or "load-failure" or "player-error")
            {
                if (scenario is "load-failure" or "player-error")
                    approve.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.True(window.IsVisible);
                close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else
            {
                if (scenario == "stale") current = false;
                approve.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if (scenario == "stale")
                {
                    Assert.True(window.IsVisible);
                    close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
                if (scenario == "double-approve") approve.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if (scenario == "cancel-during-disposal") { window.Close(); release.TrySetResult(); }
            }
            await closed.Task.WaitAsync(TimeSpan.FromSeconds(10));
            await Dispatcher.Yield();
            Assert.Equal(scenario is "approve" or "double-approve", first.IsPersonallyApproved);
            Assert.Equal(scenario == "switch-context", second.IsPersonallyApproved);
            Assert.Equal(first.IsPersonallyApproved ? 1 : 0, firstCommits);
            Assert.Equal(second.IsPersonallyApproved ? 1 : 0, secondCommits);
            Assert.Equal(scenario == "switch-context", firstDialog.IsVisible);
            Assert.Equal(scenario != "switch-context", secondDialog.IsVisible);
            Assert.True(owner.IsVisible);
            Assert.True(batch.IsVisible);
            if (scenario == "dispose-failure") Assert.NotNull(failure);
            Assert.Equal(1, player.DisposeCount);
        }
        finally
        {
            release.TrySetResult();
            await controller.CloseAsync();
            if (firstDialog.IsVisible) firstDialog.Close();
            if (secondDialog.IsVisible) secondDialog.Close();
            batch.Close();
            owner.Close();
            Directory.Delete(root, recursive: true);
        }
    }
}

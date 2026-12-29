using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutlistFeedbackUiTests
{
    [Theory]
    [InlineData(false, "Cutlist geladen.")]
    [InlineData(true, "Cutlist umgerechnet und geladen.")]
    public Task SuccessUsesOneNonFocusableInlineBanner(bool converted, string expected) => Sta(() =>
    {
        var feedback = new CutlistFeedbackBanner();
        try
        {
            Assert.Equal(Visibility.Collapsed, feedback.Visibility);
            Assert.False(feedback.Focusable);
            var operation = feedback.BeginOperation();
            feedback.ShowLoaded(operation, converted, null);
            Assert.Equal(expected, feedback.SuccessMessage);
            Assert.Equal(Visibility.Visible, feedback.Visibility);
            Assert.Equal(Visibility.Visible, ((TextBlock)feedback.FindName("SuccessText")).Visibility);
            Assert.Equal(converted, feedback.NoticeMessage.Contains("Schnittübergänge", StringComparison.Ordinal));

            var save = feedback.BeginOperation();
            feedback.ShowSaved(save, @"C:\Test\Grüße aus Göttingen.cutlist");
            Assert.Equal("Cutlist gespeichert: Grüße aus Göttingen.cutlist", feedback.SuccessMessage);
            Assert.Equal(Visibility.Visible, feedback.Visibility);
            return Task.CompletedTask;
        }
        finally { feedback.Clear(); }
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task Build79A6ImportantSizeNoticeRemainsVisibleWithOrWithoutConversion(bool converted) => Sta(async () =>
    {
        var feedback = new CutlistFeedbackBanner();
        try
        {
            feedback.ShowLoaded(feedback.BeginOperation(), converted, "Technischer Hinweis.", fileSizeMismatch: true);
            Assert.Equal(converted ? "Cutlist umgerechnet und geladen." : "", feedback.SuccessMessage);
            Assert.Contains("Cutlist geladen – abweichende Dateigröße. Bitte Schnittgrenzen prüfen.", feedback.NoticeMessage);
            Assert.Contains("Technischer Hinweis.", feedback.NoticeMessage);
            Assert.Equal(Visibility.Visible, feedback.Visibility);
            if (converted)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                while (feedback.SuccessMessage.Length != 0) await Task.Delay(30, timeout.Token);
                Assert.Equal(Visibility.Visible, feedback.Visibility);
                Assert.Contains(CutlistFeedbackBanner.FileSizeMismatchMessage, feedback.NoticeMessage);
            }
            feedback.ShowLoaded(feedback.BeginOperation(), false, null);
            Assert.Equal(string.Empty, feedback.NoticeMessage);
            Assert.Equal("Cutlist geladen.", feedback.SuccessMessage);
        }
        finally { feedback.Clear(); }
    });

    [Fact]
    public Task TimerRestartsForNewSuccessAndDoesNotHideImportantNotice() => Sta(async () =>
    {
        var feedback = new CutlistFeedbackBanner();
        try
        {
            Assert.Equal(TimeSpan.FromSeconds(4), CutlistFeedbackBanner.SuccessDuration);
            var operation = feedback.BeginOperation();
            const string notice = "Die Cutlist enthält keine gültige Bildrate.";
            feedback.ShowLoaded(operation, false, notice);
            await Task.Delay(TimeSpan.FromSeconds(2.2));

            var save = feedback.BeginOperation();
            feedback.ShowSaved(save, "Film.cutlist");
            await Task.Delay(TimeSpan.FromSeconds(2.2));
            Assert.Equal("Cutlist gespeichert: Film.cutlist", feedback.SuccessMessage);
            Assert.Equal(notice, feedback.NoticeMessage);

            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            while (feedback.SuccessMessage.Length != 0) await Task.Delay(30, timeout.Token);
            Assert.Equal(Visibility.Collapsed, ((TextBlock)feedback.FindName("SuccessText")).Visibility);
            Assert.Equal(Visibility.Visible, feedback.Visibility);
            Assert.Equal(notice, feedback.NoticeMessage);

            feedback.Clear();
            Assert.Equal(string.Empty, feedback.NoticeMessage);
            Assert.Equal(Visibility.Collapsed, feedback.Visibility);
        }
        finally { feedback.Clear(); }
    });

    [Fact]
    public Task NewerCancelledOrFailedOperationSuppressesAStaleSuccess() => Sta(() =>
    {
        var feedback = new CutlistFeedbackBanner();
        try
        {
            var load = feedback.BeginOperation();
            feedback.ShowLoaded(load, false, "Die Bildraten sind nicht zuverlässig vergleichbar.");
            var olderSave = feedback.BeginOperation();
            // A later operation has started, but is cancelled or displays its own error.
            feedback.BeginOperation();
            feedback.ShowSaved(olderSave, "Veraltet.cutlist");
            Assert.Equal(string.Empty, feedback.SuccessMessage);
            Assert.NotEmpty(feedback.NoticeMessage);

            var current = feedback.BeginOperation();
            feedback.ShowLoaded(current, false, null);
            Assert.Equal("Cutlist geladen.", feedback.SuccessMessage);
            Assert.Equal(string.Empty, feedback.NoticeMessage);
            return Task.CompletedTask;
        }
        finally { feedback.Clear(); }
    });

    [Fact]
    public Task ChangingMediaInvalidatesBothSuccessAndNoticeFromPreviousContext() => Sta(() =>
    {
        var feedback = new CutlistFeedbackBanner();
        try
        {
            var previous = feedback.BeginOperation();
            feedback.ShowLoaded(previous, false, "Voriger Bildratenhinweis.");
            feedback.Clear();
            feedback.ShowLoaded(previous, true, "Veralteter Hinweis.");
            feedback.ShowSaved(previous, "Veraltet.cutlist");
            Assert.Equal(string.Empty, feedback.SuccessMessage);
            Assert.Equal(string.Empty, feedback.NoticeMessage);
            Assert.Equal(Visibility.Collapsed, feedback.Visibility);
            return Task.CompletedTask;
        }
        finally { feedback.Clear(); }
    });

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
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }
}

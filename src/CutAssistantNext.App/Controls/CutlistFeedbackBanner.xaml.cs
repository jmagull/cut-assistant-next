using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace CutAssistantNext.App.Controls;

internal partial class CutlistFeedbackBanner : UserControl
{
    internal static readonly TimeSpan SuccessDuration = TimeSpan.FromSeconds(4);
    internal const string RatingSentMessage = "Cutlist-Bewertung gesendet.";
    private readonly DispatcherTimer _successTimer;
    private long _operation;
    private long _lastClearedOperation;

    public CutlistFeedbackBanner()
    {
        InitializeComponent();
        _successTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher)
        {
            Interval = SuccessDuration
        };
        _successTimer.Tick += (_, _) => ClearSuccess();
        Unloaded += (_, _) => Clear();
    }

    internal string SuccessMessage => SuccessText.Text;
    internal string NoticeMessage => NoticeText.Text;

    // A newer operation (even if it is cancelled or fails) supersedes an older
    // success notification. This does not change the underlying cutlist workflow.
    internal long BeginOperation()
    {
        ClearSuccess();
        return ++_operation;
    }

    internal void ShowLoaded(long operation, bool frameRateConverted, string? notice)
    {
        if (operation <= _lastClearedOperation) return;
        // The notice belongs to the actual imported cutlist, not the timer.
        // Keep it until another successful import or a media change.
        NoticeText.Text = frameRateConverted
            ? "Bitte kontrolliere anschließend sämtliche Schnittübergänge." +
              (string.IsNullOrWhiteSpace(notice) ? string.Empty : $"\n{notice}")
            : notice ?? string.Empty;
        UpdateVisibility();

        ShowSuccess(operation, frameRateConverted ? "Cutlist umgerechnet und geladen." : "Cutlist geladen.");
    }

    internal void ShowSaved(long operation, string filePath) =>
        ShowSuccess(operation, $"Cutlist gespeichert: {Path.GetFileName(filePath)}");

    internal void ShowRatingSent(long operation) => ShowSuccess(operation, RatingSentMessage);

    internal void Clear()
    {
        _lastClearedOperation = ++_operation;
        NoticeText.Text = string.Empty;
        ClearSuccess();
    }

    private void ShowSuccess(long operation, string message)
    {
        if (operation != _operation) return;
        _successTimer.Stop();
        SuccessText.Text = message;
        UpdateVisibility();
        _successTimer.Start();
    }

    private void ClearSuccess()
    {
        _successTimer.Stop();
        SuccessText.Text = string.Empty;
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        var hasSuccess = !string.IsNullOrEmpty(SuccessText.Text);
        var hasNotice = !string.IsNullOrWhiteSpace(NoticeText.Text);
        SuccessText.Visibility = hasSuccess ? Visibility.Visible : Visibility.Collapsed;
        NoticeText.Visibility = hasNotice ? Visibility.Visible : Visibility.Collapsed;
        NoticeText.Margin = hasSuccess && hasNotice ? new Thickness(0, 4, 0, 0) : new Thickness(0);
        Visibility = hasSuccess || hasNotice ? Visibility.Visible : Visibility.Collapsed;
    }
}

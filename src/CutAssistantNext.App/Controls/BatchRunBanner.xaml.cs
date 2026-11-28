using System.Windows;
using System.Windows.Controls;

namespace CutAssistantNext.App.Controls;

internal sealed record BatchRunStatus(string Detail, double? Percentage);

public partial class BatchRunBanner : UserControl
{
    public BatchRunBanner() => InitializeComponent();

    internal event Action? OpenBatchRequested;
    internal event Action? CompletionDismissed;

    internal void UpdateStatus(BatchRunStatus? status)
    {
        RunningBorder.Visibility = status is null ? Visibility.Collapsed : Visibility.Visible;
        BatchDetail.Text = status?.Detail ?? string.Empty;
        var measured = status?.Percentage is >= 0 and <= 100;
        BatchProgress.IsIndeterminate = status is not null && !measured;
        BatchProgress.Value = measured ? status!.Percentage!.Value : 0;
        BatchPercent.Text = measured ? $"{status!.Percentage:0} % im Schritt" : string.Empty;
        UpdateVisibility();
    }

    internal void UpdateCompletion(BatchCompletionNotice? notice)
    {
        CompletionBorder.Visibility = notice is null ? Visibility.Collapsed : Visibility.Visible;
        CompletionHeading.Text = notice?.Heading ?? string.Empty;
        CompletionDetail.Text = notice?.Detail ?? string.Empty;
        UpdateVisibility();
    }

    private void UpdateVisibility() =>
        Visibility = RunningBorder.Visibility == Visibility.Visible || CompletionBorder.Visibility == Visibility.Visible
            ? Visibility.Visible : Visibility.Collapsed;

    private void OpenBatch_Click(object sender, RoutedEventArgs e) => OpenBatchRequested?.Invoke();

    private void DismissCompletion_Click(object sender, RoutedEventArgs e) => CompletionDismissed?.Invoke();
}

using System.Windows;
using System.Windows.Controls;

namespace CutAssistantNext.App.Controls;

internal sealed record BatchRunStatus(string Detail, double? Percentage);

public partial class BatchRunBanner : UserControl
{
    public BatchRunBanner() => InitializeComponent();

    internal void UpdateStatus(BatchRunStatus? status)
    {
        Visibility = status is null ? Visibility.Collapsed : Visibility.Visible;
        BatchDetail.Text = status?.Detail ?? string.Empty;
        var measured = status?.Percentage is >= 0 and <= 100;
        BatchProgress.IsIndeterminate = status is not null && !measured;
        BatchProgress.Value = measured ? status!.Percentage!.Value : 0;
        BatchPercent.Text = measured ? $"{status!.Percentage:0} % im Schritt" : string.Empty;
    }
}

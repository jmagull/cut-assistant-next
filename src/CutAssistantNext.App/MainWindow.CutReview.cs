using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private CutCompletionViewModel? _repeatableCutReview;

    private void ClearRepeatableCutReview()
    {
        _repeatableCutReview = null;
        ReopenCutReviewButton.Visibility = Visibility.Collapsed;
        RepeatableCutReviewStatus.Visibility = Visibility.Collapsed;
        RepeatableCutReviewStatus.DataContext = null;
    }

    private void SetRepeatableCutReview(CutCompletionViewModel completion)
    {
        _repeatableCutReview = completion;
        ReopenCutReviewButton.Visibility = Visibility.Visible;
        RepeatableCutReviewStatus.DataContext = completion;
        RepeatableCutReviewStatus.Visibility = Visibility.Visible;
    }

    private CutReviewContext CreateCutReviewContext(CutCompletionViewModel completion, CutCompletionDialog? dialog = null)
    {
        if (completion.IsBatchCorrection)
        {
            // A correction must go through its original Batch row, never become
            // a standalone approval if that correction is no longer current.
            if (_batchCutWindow?.FindCorrectionReviewContext(completion, this, dialog) is { } correction)
                return correction;
            return new(completion, this, dialog, canApprove: () => false,
                approvalNotice: "Für diesen Korrekturstand ist keine Batch-Freigabe verfügbar.");
        }
        return new(completion, this, dialog, canApprove: () => !_shutdownStarted);
    }

    private async void ReopenCutReviewButton_Click(object sender, RoutedEventArgs e)
    {
        if (_repeatableCutReview is not { } completion || !CanOpenMedia) return;

        ReopenCutReviewButton.IsEnabled = false;
        try
        {
            // Check for a missing, moved or inaccessible output before opening the player.
            await Task.Run(() =>
            {
                using var stream = File.OpenRead(completion.OutputFilePath);
            });
            if (ReferenceEquals(completion, _repeatableCutReview) && CanOpenMedia)
                await _cutReviewController.ReviewAsync(CreateCutReviewContext(completion), index: 0);
        }
        catch (Exception error)
        {
            if (!_shutdownStarted && ReferenceEquals(completion, _repeatableCutReview))
                MessageBox.Show(this, error.Message, "Schnittprüfung konnte nicht geöffnet werden",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            ReopenCutReviewButton.IsEnabled = true;
        }
    }
}

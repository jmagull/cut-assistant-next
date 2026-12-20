using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Services;

// One concrete successful result and its exact UI/approval route. No selection lookup.
internal sealed class CutReviewContext(CutCompletionViewModel completion, Window returnWindow,
    CutCompletionDialog? completionWindow = null, Func<bool>? canApprove = null,
    Func<bool>? commit = null, Action<bool>? reviewReady = null, Action<string>? reportError = null,
    Action? additionalVerification = null, string? approvalNotice = null)
{
    internal CutCompletionViewModel Completion { get; } = completion;
    internal Window ReturnWindow { get; } = returnWindow;
    internal CutCompletionDialog? CompletionWindow { get; } = completionWindow;
    internal bool OffersApproval => canApprove is not null;
    internal string? ApprovalNotice { get; } = approvalNotice;
    internal bool CanApprove => Completion.ReviewIdentity is not null &&
        !Completion.IsPersonallyApproved && (canApprove?.Invoke() ?? false);

    internal void SetReady(bool ready) => reviewReady?.Invoke(ready);
    internal void ReportError(string message)
    {
        if (reportError is not null) reportError(message);
        else if (ReturnWindow.IsVisible)
            MessageBox.Show(ReturnWindow, message, "Persönliche Freigabe", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    internal Task<bool> ApproveAsync(Func<bool> stillExplicit) => CutReviewOutput.ApproveAsync(
        Completion.Result, Completion.ReviewIdentity, () => stillExplicit() && CanApprove,
        () =>
        {
            if (commit is not null && !commit()) return false;
            Completion.MarkPersonallyApproved();
            return true;
        }, additionalVerification);
}

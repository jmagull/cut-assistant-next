using System.Globalization;
using System.Windows;
using System.Windows.Input;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

internal partial class BatchAudioDecisionDialog : Window
{
    internal BatchAudioDecisionDialog(string film, BatchCutDecision decision, string protocol,
        Func<AudioRecoveryChoice, bool> choose)
    {
        InitializeComponent();
        if (decision.FrameTimeOffer is { } frameTime)
        {
            Title = frameTime.Title;
            DecisionView.ConfigureFrameTime(frameTime, film, protocol, isBatch: true);
            DecisionView.ChoiceRequested += choice =>
            {
                if (choice != AudioRecoveryChoice.Mp4Box || !frameTime.Available) return;
                if (choose(choice)) { if (IsVisible) Close(); }
                else DecisionView.ShowFeedback("Der Auftrag konnte noch nicht eingereiht werden. Die Entscheidung bleibt offen.");
            };
            DecisionView.CancelRequested += Close;
            return;
        }
        var fromLight = decision.LightFailureDiagnosis is not null;
        var text = decision.DialogText ?? new AudioDecisionText(
            fromLight ? AudioDecisionText.LightTitle : AudioDecisionText.NormalTitle,
            decision.LightFailureDiagnosis ?? DescribeProblem(decision.AudioGap), fromLight,
            TrackStatus: decision.VerifiedTracks ?? string.Join(Environment.NewLine, decision.UnavailableReasons ?? []),
            RepairStatus: decision.AacRepair?.Description,
            Mp4BoxStatus: decision.CanUseMp4Box
                ? fromLight ? AudioDecisionText.LightMp4BoxStatus : AudioDecisionText.NormalMp4BoxStatus
                : null);
        var choices = new List<AudioRecoveryChoice>();
        if (decision.CanUseMp4Box) choices.Add(AudioRecoveryChoice.Mp4Box);
        if (decision.CanUseOtrCanLight) choices.Add(AudioRecoveryChoice.OtrCanLight);
        if (decision.AacRepair is not null) choices.Add(AudioRecoveryChoice.RepairAacGaps);
        if (decision.VerifiedTracks is not null) choices.Add(AudioRecoveryChoice.RetainVerifiedTracks);
        if (decision.CanAuthorizeEac3Reencode) choices.Add(AudioRecoveryChoice.ReencodeEac3);

        Title = text.Title;
        DecisionView.Configure(text, film, protocol, isBatch: true, choices);
        DecisionView.ChoiceRequested += choice =>
        {
            if (choose(choice)) { if (IsVisible) Close(); }
            else DecisionView.ShowFeedback("Der Auftrag konnte noch nicht eingereiht werden. Die Entscheidung bleibt offen.");
        };
        DecisionView.CancelRequested += Close;
    }

    internal static string DescribeProblem(BatchAudioGap? gap)
    {
        if (gap is null)
            return "otr-can konnte den Ton nicht sicher verarbeiten und hat den Schnitt abgebrochen.";
        var duration = gap.Milliseconds.ToString("0.###", CultureInfo.CurrentCulture);
        var problem = gap.Count == 1 ? $"eine Audiolücke von {duration} Millisekunden" :
            $"mehrere Audiolücken von insgesamt {duration} Millisekunden";
        return $"otr-can hat {problem} festgestellt und den Schnitt sicherheitshalber abgebrochen.";
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        e.Handled = true;
        Close();
    }
}

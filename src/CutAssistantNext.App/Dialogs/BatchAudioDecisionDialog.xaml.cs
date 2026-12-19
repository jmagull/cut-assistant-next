using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

internal partial class BatchAudioDecisionDialog : Window
{
    private readonly Func<AudioRecoveryChoice, bool> _choose;

    internal BatchAudioDecisionDialog(string film, BatchCutDecision decision, string protocol,
        Func<AudioRecoveryChoice, bool> choose)
    {
        InitializeComponent();
        _choose = choose;
        FilmName.Text = film;
        if (decision.LightFailureDiagnosis is not null)
        {
            Title = HeadingText.Text = "Tonproblem beim Schneiden mit otr-can Light";
            LightAudioChoicePresentation.Apply(TracksButton, Mp4BoxButton);
        }
        Summary.Text = decision.LightFailureDiagnosis ?? DescribeProblem(decision.AudioGap);
        OptionsSummary.Text = decision.AacRepair is null && decision.VerifiedTracks is null && !decision.CanAuthorizeEac3Reencode
            ? "Eine sichere Audioreparatur ist derzeit nicht möglich."
            : "Für diesen Befund stehen die unten angezeigten Möglichkeiten zur Verfügung.";
        if (decision.LightFailureDiagnosis is not null)
            OptionsSummary.Text = string.Join(Environment.NewLine, decision.UnavailableReasons ?? []);
        if (!decision.CanUseMp4Box)
        {
            Mp4BoxHint.Visibility = Visibility.Collapsed;
            if (!decision.CanUseOtrCanLight && decision.AacRepair is null && decision.VerifiedTracks is null && !decision.CanAuthorizeEac3Reencode)
                OptionsSummary.Text += " Der Auftrag bleibt für eine spätere Entscheidung in Batch-CAN.";
        }
        OptionsSummary.Visibility = VisibleWhen(!string.IsNullOrWhiteSpace(OptionsSummary.Text));
        Mp4BoxButton.Visibility = VisibleWhen(decision.CanUseMp4Box);
        LightButton.Visibility = VisibleWhen(decision.CanUseOtrCanLight);
        AacButton.Visibility = VisibleWhen(decision.AacRepair is not null);
        TracksButton.Visibility = VisibleWhen(decision.VerifiedTracks is not null);
        Eac3Button.Visibility = VisibleWhen(decision.CanAuthorizeEac3Reencode);
        DecisionQuestion.Visibility = VisibleWhen(new[] { TracksButton, Mp4BoxButton, LightButton, AacButton, Eac3Button }
            .Any(button => button.Visibility == Visibility.Visible));
        AacButton.ToolTip = decision.AacRepair?.Description;
        TracksButton.ToolTip = decision.VerifiedTracks;
        Eac3Button.ToolTip = AudioRecoveryOffer.Eac3ReencodeNotice;
        var notices = new List<string>();
        if (decision.CanUseOtrCanLight) notices.Add(AudioRecoveryOffer.LightNotice);
        if (decision.AacRepair is not null)
            notices.Add("Die experimentelle Reparatur würde die nachgewiesenen Lücken mit Stille füllen. Fehlender Originalton lässt sich dabei nicht wiederherstellen.");
        if (decision.VerifiedTracks is { } tracks) notices.Add(tracks);
        if (decision.CanAuthorizeEac3Reencode) notices.Add(AudioRecoveryOffer.Eac3ReencodeNotice);
        OtherActions.Visibility = VisibleWhen(notices.Count > 0);
        OtherActions.Text = string.Join(Environment.NewLine, notices);
        Protocol.Text = protocol;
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

    private static Visibility VisibleWhen(bool available) => available ? Visibility.Visible : Visibility.Collapsed;

    private void Choose_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Visibility: Visibility.Visible, Tag: string value } ||
            !Enum.TryParse<AudioRecoveryChoice>(value, out var choice)) return;
        if (_choose(choice)) { if (IsVisible) Close(); }
        else Feedback.Text = "Der Auftrag konnte noch nicht eingereiht werden. Die Entscheidung bleibt offen.";
    }

    private void Later_Click(object sender, RoutedEventArgs e) => Close();

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        var show = Protocol.Visibility != Visibility.Visible;
        Protocol.Visibility = VisibleWhen(show);
        DetailsButton.Content = show ? "Technische Details ausblenden" : "Technische Details";
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        e.Handled = true;
        Close();
    }
}

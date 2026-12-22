using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

internal partial class AudioDecisionView : UserControl
{
    public AudioDecisionView() => InitializeComponent();

    internal event Action<AudioRecoveryChoice>? ChoiceRequested;
    internal event Action? CancelRequested;

    internal void Configure(AudioDecisionText text, string? film, string protocol, bool isBatch,
        IReadOnlyCollection<AudioRecoveryChoice> choices)
    {
        HeadingText.Text = text.Title;
        ShowText(FilmName, film);
        DiagnosisText.Text = text.Diagnosis;
        ShowText(TrackStatusText, text.TrackStatus);
        ShowText(RepairStatusText, text.RepairStatus);
        ShowText(Mp4BoxStatusText, text.Mp4BoxStatus);
        SetChoice(TrackButton, AudioRecoveryChoice.RetainVerifiedTracks);
        SetChoice(RetryButton, AudioRecoveryChoice.Mp4Box);
        SetChoice(LightButton, AudioRecoveryChoice.OtrCanLight);
        SetChoice(RepairButton, AudioRecoveryChoice.RepairAacGaps);
        SetChoice(Eac3ReencodeButton, AudioRecoveryChoice.ReencodeEac3);
        if (text.FromLight) LightAudioChoicePresentation.Apply(TrackButton, RetryButton);
        RepairHintText.Visibility = VisibleWhen(choices.Contains(AudioRecoveryChoice.RepairAacGaps));
        ShowText(LightHintText, choices.Contains(AudioRecoveryChoice.OtrCanLight) ? AudioRecoveryOffer.LightNotice : null);
        ShowText(Eac3HintText, choices.Contains(AudioRecoveryChoice.ReencodeEac3) ? AudioRecoveryOffer.Eac3ReencodeNotice : null);
        Mp4BoxHintText.Visibility = VisibleWhen(choices.Contains(AudioRecoveryChoice.Mp4Box));
        DecisionQuestion.Visibility = VisibleWhen(choices.Count > 0);
        BatchHint.Visibility = VisibleWhen(isBatch);
        if (isBatch && choices.Count == 0)
            BatchHint.Text = "Der Auftrag bleibt für eine spätere Entscheidung in Batch-CAN.";
        CancelButton.IsCancel = !isBatch;
        Protocol.Text = protocol;

        void SetChoice(Button button, AudioRecoveryChoice choice)
        {
            var available = choices.Contains(choice);
            button.Visibility = VisibleWhen(available);
            button.IsEnabled = available;
        }
    }

    internal void ShowFeedback(string message) => ShowText(Feedback, message);

    internal void ConfigureFrameTime(FrameTimeFallbackOffer offer, string? film, string protocol, bool isBatch)
    {
        // Same layout as the audio decision, but no audio-repair actions or wording.
        Configure(new AudioDecisionText(offer.Title, offer.Diagnosis, false,
                Mp4BoxStatus: offer.Available ? null : "MP4Box ist für diesen Auftrag nicht verfügbar."),
            film, protocol + Environment.NewLine + offer.Details, isBatch,
            offer.Available ? [AudioRecoveryChoice.Mp4Box] : []);
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = "Mit MP4Box schneiden", FontWeight = FontWeights.SemiBold });
        content.Children.Add(new TextBlock { Text = "Keyframebasierter Schnitt", Margin = new Thickness(0, 3, 0, 0) });
        RetryButton.Content = content;
        System.Windows.Automation.AutomationProperties.SetName(RetryButton, "Mit MP4Box schneiden – Keyframebasierter Schnitt");
        ShowText(Mp4BoxHintText, FrameTimeFallbackOffer.Warning);
        if (isBatch && offer.Available) BatchHint.Text = "Der Auftrag wird beim nächsten Batch-Start mit MP4Box geschnitten.";
    }

    private static Visibility VisibleWhen(bool visible) => visible ? Visibility.Visible : Visibility.Collapsed;

    private static void ShowText(TextBlock block, string? text)
    {
        block.Text = text ?? string.Empty;
        block.Visibility = VisibleWhen(!string.IsNullOrWhiteSpace(text));
    }

    private void Choose_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Visibility: Visibility.Visible, IsEnabled: true, Tag: string value } &&
            Enum.TryParse<AudioRecoveryChoice>(value, out var choice))
            ChoiceRequested?.Invoke(choice);
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        var show = Protocol.Visibility != Visibility.Visible;
        Protocol.Visibility = VisibleWhen(show);
        DetailsButton.Content = show ? "Technische Details ausblenden" : "Technische Details";
        if (show) Protocol.BringIntoView();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => CancelRequested?.Invoke();
}

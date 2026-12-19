using System.Windows;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

public partial class AudioMp4BoxFallbackDialog : GeometryWindow
{
    internal AudioMp4BoxFallbackDialog(OtrCanAudioFailureException failure)
    {
        InitializeComponent();
        Protocol.Text = failure.ToString();
        if (failure.IsUnsupportedEac3)
        {
            ShowUnsupportedEac3(mp4BoxAvailable: true, reason: null);
            UpdatePresentation(failure.IsFromLight);
            return;
        }
        Title = "Tonverarbeitung abgebrochen";
        if (failure.IsFromLight)
            Title = HeadingText.Text = "otr-can Light – Audioprüfung fehlgeschlagen";
        DiagnosisText.Text = failure.Message;
        UpdatePresentation(failure.IsFromLight);
    }

    internal AudioRecoveryChoice SelectedChoice { get; private set; } = AudioRecoveryChoice.Cancel;
    internal AudioMp4BoxFallbackDialog(AudioRecoveryOffer offer)
    {
        InitializeComponent();
        Protocol.Text = offer.Failure.ToString() + Environment.NewLine + Environment.NewLine + offer.Diagnosis;
        if (offer.CanUseOtrCanLight)
        {
            LightButton.Visibility = LightHintText.Visibility = Visibility.Visible;
            LightHintText.Text = AudioRecoveryOffer.LightNotice;
        }
        if (offer.Failure.IsUnsupportedEac3)
        {
            ShowUnsupportedEac3(offer.Mp4BoxAvailable, offer.Mp4BoxReason);
            UpdatePresentation(offer.Failure.IsFromLight);
            return;
        }
        if (offer.Failure.IsEac3PacketCopyRejected || offer.Failure.RequiresEac3Reencode)
        {
            ShowUnsupportedEac3(offer.Mp4BoxAvailable, offer.Mp4BoxReason);
            Title = "otr-can – E-AC-3 benötigt eine Entscheidung";
            HeadingText.Text = Title;
            DiagnosisText.Text = offer.Diagnosis;
            if (offer.CanReencodeEac3)
            {
                DiagnosisText.Text += Environment.NewLine + Environment.NewLine + AudioRecoveryOffer.Eac3ReencodeNotice;
                Eac3ReencodeButton.Visibility = Visibility.Visible;
            }
            RetryButton.Visibility = offer.Mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
            UpdatePresentation(offer.Failure.IsFromLight);
            return;
        }
        HeadingText.Text = offer.Failure.IsFromLight ? "otr-can Light – Audioprüfung fehlgeschlagen" : "otr-can – Audioproblem erkannt";
        if (offer.Failure.IsFromLight)
            Title = HeadingText.Text;
        DiagnosisText.Text = offer.Diagnosis;
        if (!offer.Failure.IsFromLight)
        {
            RepairStatusText.Visibility = Visibility.Visible;
            RepairStatusText.Text = offer.RepairStatus;
        }
        RepairHintText.Visibility = offer.Repair.IsAvailable ? Visibility.Visible : Visibility.Collapsed;
        RepairButton.Visibility = offer.Repair.IsAvailable ? Visibility.Visible : Visibility.Collapsed;
        RepairButton.IsEnabled = offer.Repair.IsAvailable;
        if (offer.TrackRecovery is { } tracks)
        {
            TrackStatusText.Visibility = Visibility.Visible;
            TrackStatusText.Text = offer.TrackStatus;
            TrackButton.Visibility = tracks.IsAvailable ? Visibility.Visible : Visibility.Collapsed;
            TrackButton.IsEnabled = tracks.IsAvailable;
        }
        RetryButton.Content = "Mit MP4Box schneiden";
        RetryButton.IsEnabled = offer.Mp4BoxAvailable;
        RetryButton.Visibility = offer.Mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
        if (!offer.Mp4BoxAvailable) Mp4BoxStatusText.Text = offer.Mp4BoxStatus;
        if (offer.Failure.IsFromLight && !offer.Mp4BoxAvailable)
            Mp4BoxHintText.Visibility = Visibility.Collapsed;
        UpdatePresentation(offer.Failure.IsFromLight);
    }

    private void UpdatePresentation(bool fromLight)
    {
        if (fromLight)
        {
            Title = HeadingText.Text = "otr-can Light – Audioprüfung fehlgeschlagen";
            LightAudioChoicePresentation.Apply(TrackButton, RetryButton);
            if (RetryButton.Visibility == Visibility.Visible)
                Mp4BoxStatusText.Text = "MP4Box verwendet dieselben Behaltebereiche.";
            Mp4BoxHintText.Visibility = RetryButton.Visibility;
        }
        DecisionQuestion.Visibility = new[] { TrackButton, RetryButton, LightButton, RepairButton, Eac3ReencodeButton }
            .Any(button => button.Visibility == Visibility.Visible && button.IsEnabled) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ShowUnsupportedEac3(bool mp4BoxAvailable, string? reason)
    {
        Title = "otr-can – EAC3-Tonspur erkannt";
        HeadingText.Text = Title;
        DiagnosisText.Text = AudioRecoveryOffer.UnsupportedEac3Notice;
        RetryButton.Content = "Mit MP4Box schneiden";
        RetryButton.IsEnabled = mp4BoxAvailable;
        RetryButton.Visibility = mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
        RepairButton.IsEnabled = false;
        TrackButton.IsEnabled = false;
        Mp4BoxHintText.Visibility = mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
        Mp4BoxStatusText.Visibility = mp4BoxAvailable ? Visibility.Collapsed : Visibility.Visible;
        if (!mp4BoxAvailable)
            Mp4BoxStatusText.Text = "MP4Box ist über die aktuellen Einstellungen nicht verfügbar: " + reason;
    }

    private void DetailsClick(object sender, RoutedEventArgs e)
    {
        var show = Protocol.Visibility != Visibility.Visible;
        Protocol.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        DetailsButton.Content = show ? "Technische Details ausblenden" : "Technische Details";
        if (show) Protocol.BringIntoView();
    }

    private void Eac3ReencodeClick(object sender, RoutedEventArgs e)
    {
        if (Eac3ReencodeButton.Visibility != Visibility.Visible) return;
        SelectedChoice = AudioRecoveryChoice.ReencodeEac3;
        DialogResult = true;
    }

    private void LightClick(object sender, RoutedEventArgs e)
    {
        if (LightButton.Visibility != Visibility.Visible) return;
        SelectedChoice = AudioRecoveryChoice.OtrCanLight;
        DialogResult = true;
    }

    private void RetryClick(object sender, RoutedEventArgs e)
    { if (RetryButton.IsEnabled && RetryButton.Visibility == Visibility.Visible) { SelectedChoice = AudioRecoveryChoice.Mp4Box; DialogResult = true; } }
    private void TrackClick(object sender, RoutedEventArgs e)
    { if (TrackButton.IsEnabled && TrackButton.Visibility == Visibility.Visible) { SelectedChoice = AudioRecoveryChoice.RetainVerifiedTracks; DialogResult = true; } }
    private void RepairClick(object sender, RoutedEventArgs e)
    { if (RepairButton.IsEnabled) { SelectedChoice = AudioRecoveryChoice.RepairAacGaps; DialogResult = true; } }
}

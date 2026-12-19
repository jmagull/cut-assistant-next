using System.Windows;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

public partial class AudioMp4BoxFallbackDialog : GeometryWindow
{
    internal AudioMp4BoxFallbackDialog(OtrCanAudioFailureException failure)
    {
        InitializeComponent();
        if (failure.IsUnsupportedEac3)
        {
            ShowUnsupportedEac3(mp4BoxAvailable: true, reason: null);
            return;
        }
        Title = "Tonverarbeitung abgebrochen";
        if (failure.IsFromLight)
            Title = HeadingText.Text = "otr-can Light – Audioprüfung fehlgeschlagen";
        DiagnosisText.Text = failure.Message;
    }

    internal AudioRecoveryChoice SelectedChoice { get; private set; } = AudioRecoveryChoice.Cancel;
    internal AudioMp4BoxFallbackDialog(AudioRecoveryOffer offer)
    {
        InitializeComponent();
        if (offer.CanUseOtrCanLight)
        {
            LightButton.Visibility = LightHintText.Visibility = Visibility.Visible;
            LightHintText.Text = AudioRecoveryOffer.LightNotice;
        }
        if (offer.Failure.IsUnsupportedEac3)
        {
            ShowUnsupportedEac3(offer.Mp4BoxAvailable, offer.Mp4BoxReason);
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
            if (offer.Failure.IsFromLight)
                TrackButton.Content = "Mit geprüften Tonspuren erneut schneiden";
        }
        RetryButton.Content = "Mit MP4Box schneiden";
        RetryButton.IsEnabled = offer.Mp4BoxAvailable;
        RetryButton.Visibility = offer.Mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
        if (!offer.Mp4BoxAvailable) Mp4BoxStatusText.Text = offer.Mp4BoxStatus;
        if (offer.Failure.IsFromLight && !offer.Mp4BoxAvailable)
            Mp4BoxHintText.Visibility = Visibility.Collapsed;
    }
    private void ShowUnsupportedEac3(bool mp4BoxAvailable, string? reason)
    {
        Title = "otr-can – EAC3-Tonspur erkannt";
        HeadingText.Text = Title;
        DiagnosisText.Text = AudioRecoveryOffer.UnsupportedEac3Notice;
        if (mp4BoxAvailable)
            DiagnosisText.Text += Environment.NewLine + Environment.NewLine + "Möchtest du den Film stattdessen mit MP4Box schneiden?";
        RetryButton.Content = "Mit MP4Box schneiden";
        RetryButton.IsEnabled = mp4BoxAvailable;
        RetryButton.Visibility = mp4BoxAvailable ? Visibility.Visible : Visibility.Collapsed;
        RepairButton.IsEnabled = false;
        TrackButton.IsEnabled = false;
        Mp4BoxHintText.Visibility = Visibility.Collapsed;
        Mp4BoxStatusText.Visibility = mp4BoxAvailable ? Visibility.Collapsed : Visibility.Visible;
        if (!mp4BoxAvailable)
            Mp4BoxStatusText.Text = "MP4Box ist über die aktuellen Einstellungen nicht verfügbar: " + reason;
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
    { SelectedChoice = AudioRecoveryChoice.Mp4Box; DialogResult = true; }
    private void TrackClick(object sender, RoutedEventArgs e)
    { if (TrackButton.IsEnabled && TrackButton.Visibility == Visibility.Visible) { SelectedChoice = AudioRecoveryChoice.RetainVerifiedTracks; DialogResult = true; } }
    private void RepairClick(object sender, RoutedEventArgs e)
    { if (RepairButton.IsEnabled) { SelectedChoice = AudioRecoveryChoice.RepairAacGaps; DialogResult = true; } }
}

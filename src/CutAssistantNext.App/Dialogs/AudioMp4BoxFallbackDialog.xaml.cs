using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Dialogs;

public partial class AudioMp4BoxFallbackDialog : GeometryWindow
{
    internal AudioMp4BoxFallbackDialog(FrameTimeFallbackOffer offer, string? film = null)
    {
        InitializeComponent();
        Title = offer.Title;
        DecisionView.ConfigureFrameTime(offer, film, string.Empty, isBatch: false);
        DecisionView.ChoiceRequested += choice =>
        {
            if (choice != AudioRecoveryChoice.Mp4Box || !offer.Available) return;
            SelectedChoice = choice;
            DialogResult = true;
        };
    }
    internal AudioMp4BoxFallbackDialog(OtrCanAudioFailureException failure, string? film = null)
        : this(new AudioRecoveryOffer(failure, new AacGapRepairOffer("Nicht verfügbar.")), film, legacy: true)
    {
    }

    internal AudioMp4BoxFallbackDialog(AudioRecoveryOffer offer, string? film = null)
        : this(offer, film, legacy: false)
    {
    }

    private AudioMp4BoxFallbackDialog(AudioRecoveryOffer offer, string? film, bool legacy)
    {
        InitializeComponent();
        var text = AudioDecisionText.FromOffer(offer);
        if (legacy) text = text with { RepairStatus = null };
        var choices = new List<AudioRecoveryChoice>();
        if (offer.Mp4BoxAvailable) choices.Add(AudioRecoveryChoice.Mp4Box);
        if (offer.CanUseOtrCanLight) choices.Add(AudioRecoveryChoice.OtrCanLight);
        if (offer.Failure.IsEac3PacketCopyRejected || offer.Failure.RequiresEac3Reencode)
        {
            if (offer.CanReencodeEac3) choices.Add(AudioRecoveryChoice.ReencodeEac3);
        }
        else if (!offer.Failure.IsUnsupportedEac3)
        {
            if (offer.Repair.IsAvailable) choices.Add(AudioRecoveryChoice.RepairAacGaps);
            if (offer.TrackRecovery is { IsAvailable: true }) choices.Add(AudioRecoveryChoice.RetainVerifiedTracks);
        }

        Title = text.Title;
        DecisionView.Configure(text, film, offer.Failure + Environment.NewLine + Environment.NewLine + offer.Diagnosis,
            isBatch: false, choices);
        DecisionView.ChoiceRequested += choice =>
        {
            SelectedChoice = choice;
            DialogResult = true;
        };
    }

    internal AudioRecoveryChoice SelectedChoice { get; private set; } = AudioRecoveryChoice.Cancel;
}

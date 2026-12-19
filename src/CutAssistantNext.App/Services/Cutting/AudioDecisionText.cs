namespace CutAssistantNext.App.Services.Cutting;

/// <summary>Display data captured while the audio recovery offer is available.</summary>
internal sealed record AudioDecisionText(string Title, string Diagnosis, bool FromLight,
    string? TrackStatus = null, string? RepairStatus = null, string? Mp4BoxStatus = null)
{
    internal const string LightTitle = "otr-can Light – Audioprüfung fehlgeschlagen";
    internal const string NormalTitle = "otr-can – Audioproblem erkannt";
    internal const string LightMp4BoxStatus = "MP4Box verwendet dieselben Behaltebereiche.";
    internal const string NormalMp4BoxStatus = "Du kannst den vollständigen Schnitt mit MP4Box erneut starten. CAN verwendet die MP4Box-Konfiguration aus Deinen Einstellungen und dieselben Schnittbereiche. Falls nötig, wird das Video zuvor ohne Neukodierung in eine MP4-Arbeitskopie umgepackt.";

    internal static AudioDecisionText FromOffer(AudioRecoveryOffer offer)
    {
        var failure = offer.Failure;
        var eac3Decision = failure.IsUnsupportedEac3 || failure.IsEac3PacketCopyRejected || failure.RequiresEac3Reencode;
        var title = failure.IsFromLight ? LightTitle : failure.IsUnsupportedEac3 ? "otr-can – EAC3-Tonspur erkannt" :
            eac3Decision ? "otr-can – E-AC-3 benötigt eine Entscheidung" : NormalTitle;
        var diagnosis = offer.Diagnosis;
        if (!failure.IsUnsupportedEac3 && !string.Equals(diagnosis, failure.Message, StringComparison.Ordinal))
            diagnosis += Environment.NewLine + failure.Message;
        var mp4BoxStatus = !offer.Mp4BoxAvailable ? offer.Mp4BoxStatus :
            failure.IsFromLight ? LightMp4BoxStatus : eac3Decision ? null : NormalMp4BoxStatus;
        return new(title, diagnosis, failure.IsFromLight,
            TrackStatus: eac3Decision ? null : offer.TrackStatus,
            RepairStatus: failure.IsFromLight || eac3Decision ? null : offer.RepairStatus,
            Mp4BoxStatus: mp4BoxStatus);
    }
}

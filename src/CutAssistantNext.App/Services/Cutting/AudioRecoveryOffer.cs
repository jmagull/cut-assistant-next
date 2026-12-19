using CutAssistantNext.Core.Cutting;
namespace CutAssistantNext.App.Services.Cutting;

internal enum AudioRecoveryChoice { Cancel, Mp4Box, RepairAacGaps, RetainVerifiedTracks, ReencodeEac3, OtrCanLight }
internal interface IAacGapRepair
{
    Task<AacGapRepairOffer> AssessAsync(CutRequest request, OtrCanAudioFailureException failure, IProgress<CutProgressUpdate>? progress, CancellationToken token);
}
/// <summary>Owns immutable preflight inputs until the decision and at most one restart.</summary>
internal sealed class AacGapRepairOffer(string description,
 Func<CutRequest, IProgress<CutProgressUpdate>?, CancellationToken, Task<CutResult>>? run = null,
 Func<ValueTask>? dispose = null, string? evidence = null) : IAsyncDisposable
{
    private int _started;
    internal bool IsAvailable => run is not null;
    internal string Description => description;
    internal string? Evidence => evidence;
    internal Task<CutResult> RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (run is null || Interlocked.Exchange(ref _started, 1) != 0) throw new InvalidOperationException("Für diesen Auftrag ist kein weiterer Reparaturversuch freigegeben.");
        return run(request, progress, token);
    }
    public ValueTask DisposeAsync() => dispose?.Invoke() ?? ValueTask.CompletedTask;
}
internal sealed record AudioRecoveryOffer(OtrCanAudioFailureException Failure, AacGapRepairOffer Repair,
 bool Mp4BoxAvailable = true, string? Mp4BoxReason = null, string? RepairFailure = null,
 AudioTrackRecoveryOffer? TrackRecovery = null, string? TrackRecoveryFailure = null,
 bool CanReencodeEac3 = false, string? Eac3ReencodeFailure = null, bool CanUseOtrCanLight = false)
{
    internal const string LightNotice =
        "otr-can Light schneidet framegenau und kopiert die vorhandenen Tonpakete. Vorhandene Tonfehler werden " +
        "nicht repariert. Kurze hörbare Übergänge sind möglich. Bitte Bild, Ton und Synchronität kontrollieren.";

    internal const string Eac3ReencodeNotice =
        "otr-can kodiert die betroffene E-AC-3-Tonspur verlustbehaftet erneut als E-AC-3. " +
        "Bild-Schnittgrenzen und Spurfolge bleiben erhalten. Die übrigen Tonspuren werden wie im regulären Schnitt verarbeitet. " +
        "Die Verarbeitung kann länger dauern.";

    internal const string UnsupportedEac3Notice =
        "Eine EAC3-Tonspur wurde erkannt. Der verwendete otr-can-Schnittmotor unterstützt dieses Audioformat derzeit noch nicht.";

    internal string RepairStatus => Repair.IsAvailable ? Repair.Description :
        "Experimentelle AAC-Reparatur nicht verfügbar: " + Repair.Description;

    internal string? TrackStatus => TrackRecovery is { } tracks
        ? tracks.IsAvailable ? tracks.Description : "Spur-Abwahl nicht verfügbar. " + tracks.Description
        : Failure.IsUnsupportedEac3 || Failure.IsEac3PacketCopyRejected || Failure.RequiresEac3Reencode
            ? "Spur-Abwahl ist für diesen E-AC-3-Befund nicht freigegeben."
            : null;

    internal string Mp4BoxStatus => "MP4Box ist über die aktuellen Einstellungen nicht verfügbar: " + Mp4BoxReason;

    internal string Diagnosis => Eac3ReencodeFailure is { } eac3
        ? "Die bestätigte E-AC-3-Neukodierung wurde abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + eac3
        : (RepairFailure, TrackRecoveryFailure) switch
    {
        (string repair, _) => "Auch die experimentelle AAC-Reparatur wurde sicher abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + repair,
        (_, string tracks) => "Der bestätigte Schnitt mit abgewählter Tonspur wurde abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + tracks,
        _ => Failure.IsUnsupportedEac3 ? UnsupportedEac3Notice : Failure.Message
    };
}

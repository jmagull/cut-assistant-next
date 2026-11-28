using CutAssistantNext.Core.Cutting;
namespace CutAssistantNext.App.Services.Cutting;

internal enum AudioRecoveryChoice { Cancel, Mp4Box, RepairAacGaps, RetainVerifiedTracks, ReencodeEac3 }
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
 bool CanReencodeEac3 = false, string? Eac3ReencodeFailure = null)
{
    internal const string Eac3ReencodeNotice =
        "otr-can kodiert die betroffene E-AC-3-Tonspur verlustbehaftet erneut als E-AC-3. " +
        "Bild-Schnittgrenzen und Spurfolge bleiben erhalten. Die übrigen Tonspuren werden wie im regulären Schnitt verarbeitet. " +
        "Die Verarbeitung kann länger dauern.";

    internal string Diagnosis => Eac3ReencodeFailure is { } eac3
        ? "Die bestätigte E-AC-3-Neukodierung wurde abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + eac3
        : (RepairFailure, TrackRecoveryFailure) switch
    {
        (string repair, _) => "Auch die experimentelle AAC-Reparatur wurde sicher abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + repair,
        (_, string tracks) => "Der Schnitt mit den geprüften Resttonspuren wurde abgebrochen. Es wurde keine geprüfte Ausgabe übernommen. " + tracks,
        _ => Failure.Message
    };
}

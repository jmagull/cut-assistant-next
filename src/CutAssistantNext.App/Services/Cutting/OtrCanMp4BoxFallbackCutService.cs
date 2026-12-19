using CutAssistantNext.Core.Cutting;

namespace CutAssistantNext.App.Services.Cutting;

/// <summary>One explicit alternative attempt after the failed engine has finished cleanup.</summary>
internal sealed class OtrCanMp4BoxFallbackCutService : ICutEngine
{
    private readonly ICutEngine normal;
    private readonly Func<IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> alternative;
    private readonly Func<OtrCanAudioFailureException, CancellationToken, Task<bool>>? confirm;
    private readonly Func<AudioRecoveryOffer, CancellationToken, Task<AudioRecoveryChoice>>? choose;
    private readonly IAacGapRepair? repair;
    private readonly Func<OtrCanAudioFailureException, CancellationToken, Task<ICutEngine?>>? lightAlternative;
    private readonly IAudioTrackRecovery? trackRecovery;
    private readonly Func<CancellationToken, Task<(bool Available, string? Reason)>>? availability;
    internal bool UsedAacRepair { get; private set; }
    internal OtrCanMp4BoxFallbackCutService(ICutEngine normal, Func<IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> alternative, Func<OtrCanAudioFailureException, CancellationToken, Task<bool>> confirm)
    { this.normal = normal; this.alternative = alternative; this.confirm = confirm; }
    internal OtrCanMp4BoxFallbackCutService(ICutEngine normal, Func<IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> alternative, Func<AudioRecoveryOffer, CancellationToken, Task<AudioRecoveryChoice>> choose, IAacGapRepair? repair, Func<CancellationToken, Task<(bool Available, string? Reason)>> availability,
        IAudioTrackRecovery? trackRecovery = null,
        Func<OtrCanAudioFailureException, CancellationToken, Task<ICutEngine?>>? lightAlternative = null)
    {
        this.normal = normal; this.alternative = alternative; this.choose = choose;
        this.repair = repair; this.availability = availability; this.trackRecovery = trackRecovery;
        this.lightAlternative = lightAlternative;
    }
    internal const string Notice = "MP4Box-Fallback: ausdrücklich gewählter keyframebasierter Schnitt mit MP4Box. " +
        "Dies ist keine nachgewiesene Audioreparatur. MP4Box repariert vorhandene Tonfehler nicht. Bitte Bild, Ton, Tonsynchronität und alle Schnittübergänge persönlich kontrollieren.";
    internal bool UsedMp4Box { get; private set; }
    internal bool UsedOtrCanLight { get; private set; }

    public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default) =>
        _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

    public async Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        UsedMp4Box = false; UsedAacRepair = false; UsedOtrCanLight = false;
        try { return await normal.RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false); }
        catch (OtrCanAudioFailureException failure)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report(new(CutProgressKind.Output, failure.Message));
            var engineName = failure.IsFromLight ? "otr-can Light" : "otr-can";
            var status = choose is null ? "Entscheidung über MP4Box …" : "verfügbare Möglichkeiten werden geprüft …";
            progress?.Report(new(CutProgressKind.Status, $"{engineName}: Tonfehler – {status}"));
            if (choose is not null)
            {
                // Normal cleanup has ended before any preflight, decision or restart.
                var requiresEac3Decision = failure.IsUnsupportedEac3 || failure.IsEac3PacketCopyRejected || failure.RequiresEac3Reencode;
                await using var assessment = (failure.IsFromLight, requiresEac3Decision) switch
                {
                    (true, _) => new AacGapRepairOffer("otr-can Light kopiert Tonpakete unverändert."),
                    (_, true) => new AacGapRepairOffer("Für diese E-AC-3-Spur ist die experimentelle AAC-Reparatur nicht anwendbar."),
                    _ => await repair!.AssessAsync(request, failure, progress, cancellationToken).ConfigureAwait(false)
                };
                using var tracks = requiresEac3Decision || trackRecovery is null ? null :
                    await trackRecovery.AssessAsync(request, failure, progress, cancellationToken).ConfigureAwait(false);
                var mp4 = await availability!(cancellationToken).ConfigureAwait(false);
                var light = lightAlternative is null ? null : await lightAlternative(failure, cancellationToken).ConfigureAwait(false);
                var offer = new AudioRecoveryOffer(failure, assessment, mp4.Available, mp4.Reason, TrackRecovery: tracks,
                    CanReencodeEac3: failure.RequiresEac3Reencode && !request.AllowEac3Reencode, CanUseOtrCanLight: light is not null);
                var choice = await choose(offer, cancellationToken).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();
                if (choice == AudioRecoveryChoice.RepairAacGaps)
                {
                    if (!assessment.IsAvailable) throw new InvalidOperationException("Eine nicht nachgewiesene Reparatur wurde nicht angeboten.");
                    progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigt: vollständiger otr-can-Neustart mit experimenteller, positionsgenauer AAC-Lückenreparatur."));
                    try
                    {
                        var repaired = await assessment.RunAsync(request, progress, cancellationToken).ConfigureAwait(false);
                        UsedAacRepair = true;
                        return repaired;
                    }
                    catch (Exception error) when (error is not OperationCanceledException)
                    {
                        progress?.Report(new(CutProgressKind.Output, "AAC-Reparatur fehlgeschlagen; keine erfolgreiche Ausgabe: " + error));
                        var unavailable = new AacGapRepairOffer("Der bestätigte Reparaturversuch ist fehlgeschlagen. Kein weiterer Reparaturversuch für diesen Auftrag.");
                        choice = await choose(Mp4BoxOrCancel(offer) with
                        {
                            Repair = unavailable, RepairFailure = error.Message,
                        }, cancellationToken).ConfigureAwait(false);
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                }
                else if (choice == AudioRecoveryChoice.ReencodeEac3)
                {
                    if (!offer.CanReencodeEac3)
                        throw new InvalidOperationException("Für diesen Auftrag wurde keine E-AC-3-Neukodierung angeboten.");
                    progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigt: " + AudioRecoveryOffer.Eac3ReencodeNotice));
                    try
                    {
                        return await normal.RunWithResultAsync(request.WithEac3ReencodeConsent(), progress, cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception error) when (error is not OperationCanceledException and not OutOfMemoryException)
                    {
                        progress?.Report(new(CutProgressKind.Output, "Bestätigte E-AC-3-Neukodierung fehlgeschlagen: " + error));
                        choice = await choose(Mp4BoxOrCancel(offer) with { Eac3ReencodeFailure = error.Message }, cancellationToken)
                            .ConfigureAwait(false);
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                }
                else if (choice == AudioRecoveryChoice.RetainVerifiedTracks)
                {
                    var restart = tracks?.Restart ??
                        throw new InvalidOperationException("Für diesen Auftrag wurde keine sichere Spur-Abwahl angeboten.");
                    try
                    {
                        return await restart(cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception error) when (error is not OperationCanceledException)
                    {
                        progress?.Report(new(CutProgressKind.Output, "Bestätigter Schnitt mit Resttonspuren fehlgeschlagen: " + error));
                        var unavailable = new AudioTrackRecoveryOffer("Der bestätigte Neustart ist fehlgeschlagen. Ein weiterer Versuch ist für diesen Auftrag gesperrt.");
                        choice = await choose(Mp4BoxOrCancel(offer) with { TrackRecovery = unavailable, TrackRecoveryFailure = error.Message },
                            cancellationToken).ConfigureAwait(false);
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                }
                if (choice == AudioRecoveryChoice.OtrCanLight && light is not null)
                {
                    progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigter Neustart mit otr-can Light. " + AudioRecoveryOffer.LightNotice));
                    var lightResult = await light.RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);
                    UsedMp4Box = light is OtrCanMp4BoxFallbackCutService { UsedMp4Box: true };
                    UsedOtrCanLight = !UsedMp4Box;
                    return lightResult;
                }
                if (choice == AudioRecoveryChoice.Cancel) throw new OperationCanceledException("Schnitt durch Benutzerentscheidung abgebrochen; kein weiterer Motor gestartet.", failure, cancellationToken);
                if (choice != AudioRecoveryChoice.Mp4Box || !mp4.Available) throw new InvalidOperationException("Diese weitere Verarbeitung ist für den Auftrag nicht verfügbar.");
            }
            else if (!await confirm!(failure, cancellationToken).ConfigureAwait(false)) throw;
            var result = await RunMp4BoxAsync(alternative, request, progress, cancellationToken).ConfigureAwait(false);
            UsedMp4Box = true;
            return result;
        }
    }

    private static AudioRecoveryOffer Mp4BoxOrCancel(AudioRecoveryOffer offer) => offer with
    {
        Repair = offer.Repair.IsAvailable
            ? new AacGapRepairOffer("Nach dem fehlgeschlagenen Folgeversuch ist keine weitere AAC-Reparatur freigegeben.")
            : offer.Repair,
        TrackRecovery = offer.TrackRecovery is { IsAvailable: true }
            ? new AudioTrackRecoveryOffer("Nach dem fehlgeschlagenen Folgeversuch ist keine weitere Spur-Abwahl freigegeben.")
            : offer.TrackRecovery,
        CanReencodeEac3 = false,
    };

    internal static async Task<CutResult> RunMp4BoxAsync(
        Func<IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> create,
        CutRequest request, IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigt: vollständiger Neustart mit MP4Box und unveränderten Behaltebereichen."));
        progress?.Report(new(CutProgressKind.Status, "MP4Box-Verfügbarkeit wird geprüft …"));
        var engine = await create(progress, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        var result = await engine.RunWithResultAsync(request, progress, token).ConfigureAwait(false);
        progress?.Report(new(CutProgressKind.Output, Notice));
        return new(result.OutputFilePath, result.Timeline, result.TimingKind,
            Notice + (string.IsNullOrWhiteSpace(result.Notice) ? "" : " " + result.Notice));
    }
}

using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.App.Services.Cutting;

/// <summary>Evidence belongs to this failed attempt, not the current selection or a temporary source.</summary>
internal sealed record FrameTimeFallbackEvidence(CutRequest OriginalRequest, CutOutputIdentity SourceIdentity,
    CutOutputIdentity? ExpectedTarget, bool NeedsPreparation, string IndexerPath, string TimecodeHash, string KeyframeHash)
{
    internal async Task VerifyAsync(CutRequest request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!StringComparer.OrdinalIgnoreCase.Equals(request.OriginalFilePath, OriginalRequest.OriginalFilePath) ||
            !StringComparer.OrdinalIgnoreCase.Equals(request.SourceFilePath, request.OriginalFilePath) ||
            !StringComparer.OrdinalIgnoreCase.Equals(request.OutputFilePath, OriginalRequest.OutputFilePath) ||
            !StringComparer.OrdinalIgnoreCase.Equals(request.WorkingDirectory, OriginalRequest.WorkingDirectory) ||
            request.FramesPerSecond != OriginalRequest.FramesPerSecond ||
            request.OverwriteExistingOutput != OriginalRequest.OverwriteExistingOutput ||
            request.AllowEac3Reencode != OriginalRequest.AllowEac3Reencode ||
            !request.KeepSegments.SequenceEqual(OriginalRequest.KeepSegments))
            throw new InvalidOperationException("Der bestätigte Bildzeit-Fallback passt nicht mehr zum Schnittauftrag.");
        if (await CutOutputIdentityVerifier.ReadAsync(request.OriginalFilePath, token).ConfigureAwait(false) != SourceIdentity)
            throw new IOException("Die Originalaufnahme hat sich seit der Bildzeitprüfung geändert.");
        if (Directory.Exists(request.OutputFilePath) || File.Exists(request.OutputFilePath) != (ExpectedTarget is not null))
            throw new IOException("Das Ausgabeziel hat sich seit der Bildzeitprüfung geändert.");
        if (ExpectedTarget is not null)
            await CutOutputIdentityVerifier.ValidateAsync(request.OutputFilePath, ExpectedTarget, fullHash: true, token).ConfigureAwait(false);
    }
}

internal sealed class OtrCanFrameTimeFailureException(bool fromLight, InvalidDataException cause,
    FrameTimeFallbackEvidence evidence) : InvalidOperationException(cause.Message, cause)
{
    internal bool FromLight { get; } = fromLight;
    internal FrameTimeFallbackEvidence Evidence { get; } = evidence;
}

internal sealed record FrameTimeFallbackOffer(OtrCanFrameTimeFailureException Failure, bool Available, string? Reason)
{
    internal const string Warning = "MP4Box repariert vorhandene Bildzeitfehler nicht. Schnittgrenzen können abweichen. Bitte Bild, Ton, Synchronität und alle Schnittübergänge persönlich kontrollieren.";
    internal const string Notice = "MP4Box-Fallback: ausdrücklich gewählter keyframebasierter Schnitt wegen nicht eindeutiger Bildzeiten. " + Warning;
    internal string Motor => Failure.FromLight ? "otr-can Light" : "otr-can";
    internal string Title => Motor + " – Bildzeitfehler";
    internal string Diagnosis => $"Die Bildzeiten dieser Aufnahme sind nicht eindeutig. Ein verlässlich framegenauer Schnitt mit {Motor} kann deshalb nicht gewährleistet werden. Der Schnitt wurde sicher abgebrochen.";
    internal string Details => Failure + (Reason is null ? "" : Environment.NewLine + Reason);
}

/// <summary>Runs outside the failed motor/preparation scope. Only an explicit choice starts a fresh protected alternate engine.</summary>
internal sealed class FrameTimeFallback(
    Func<FrameTimeFallbackEvidence, CancellationToken, Task<(bool Available, string? Reason)>> availability,
    Func<FrameTimeFallbackEvidence, IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> create)
{
    internal async Task<CutResult> DecideAsync(OtrCanFrameTimeFailureException failure, CutRequest request,
        Func<FrameTimeFallbackOffer, CancellationToken, Task<bool>> choose,
        IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await failure.Evidence.VerifyAsync(request, token).ConfigureAwait(false);
        var (available, reason) = await availability(failure.Evidence, token).ConfigureAwait(false);
        var offer = new FrameTimeFallbackOffer(failure, available, reason);
        progress?.Report(new(CutProgressKind.Output, offer.Title + ": " + failure.Message + (reason is null ? "" : "\n" + reason)));
        if (!await choose(offer, token).ConfigureAwait(false))
            throw new OperationCanceledException("Bildzeitentscheidung abgebrochen; kein weiterer Motor gestartet.", failure, token);
        if (!available) throw new InvalidOperationException("MP4Box ist für diesen Auftrag nicht verfügbar.");
        return await RetryAsync(failure.Evidence, request, progress, token).ConfigureAwait(false);
    }

    internal async Task<CutResult> RetryAsync(FrameTimeFallbackEvidence evidence, CutRequest request,
        IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        // Keep the original read-only until the verified result has been produced.
        using var source = new FileStream(request.OriginalFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        await evidence.VerifyAsync(request, token).ConfigureAwait(false);
        var (available, reason) = await availability(evidence, token).ConfigureAwait(false);
        if (!available) throw new InvalidOperationException(reason ?? "MP4Box ist nicht mehr verfügbar.");
        var engine = await create(evidence, progress, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigter MP4Box-Neustart nach Bildzeitfehler; unveränderte Behaltebereiche."));
        var result = await engine.RunWithResultAsync(request, progress, token).ConfigureAwait(false);
        progress?.Report(new(CutProgressKind.Output, FrameTimeFallbackOffer.Notice));
        return new(result.OutputFilePath, result.Timeline, result.TimingKind,
            FrameTimeFallbackOffer.Notice + (string.IsNullOrWhiteSpace(result.Notice) ? "" : " " + result.Notice));
    }
}

internal sealed class FrameTimeDecisionEngine(ICutEngine normal, FrameTimeFallback fallback,
    Func<FrameTimeFallbackOffer, CancellationToken, Task<bool>> choose) : ICutEngine
{
    internal bool UsedMp4Box { get; private set; }
    public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
        _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

    public async Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        UsedMp4Box = false;
        try { return await normal.RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false); }
        catch (OtrCanFrameTimeFailureException failure)
        {
            var result = await fallback.DecideAsync(failure, request, choose, progress, cancellationToken).ConfigureAwait(false);
            UsedMp4Box = true;
            return result;
        }
    }
}

internal sealed class ConfirmedFrameTimeEngine(FrameTimeFallback fallback, FrameTimeFallbackEvidence evidence) : ICutEngine
{
    public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
        _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

    public Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default) => fallback.RetryAsync(evidence, request, progress, cancellationToken);
}

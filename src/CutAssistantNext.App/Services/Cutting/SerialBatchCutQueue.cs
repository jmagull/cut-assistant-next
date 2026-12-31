using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.App.Services;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record BatchCutJob(CutEngineKind Engine, CutRequest Request)
{
    internal Guid Id { get; } = Guid.NewGuid();
    internal bool IsAutoBatch { get; init; }
    // A preparation notice has no executable cut plan. Even accidental requeueing
    // must not be able to run its display-only request.
    internal bool PreparationOnly { get; init; }
    internal IReadOnlyList<string> PreparationNotes { get; init; } = [];

    internal static BatchCutJob PreparationNotice(string source, CutEngineKind engine)
    {
        var path = Path.GetFullPath(source);
        var displayOnly = new CutRequest(path, path + ".can-not-prepared.mp4",
            [new KeepSegment(TimeSpan.Zero, TimeSpan.FromTicks(1))]);
        return new(engine, displayOnly) { IsAutoBatch = true, PreparationOnly = true };
    }
    internal CutEditingMode EditingMode { get; init; }
    internal string? SavedCutlistPath { get; init; }
    internal BatchCutlistStorage? DirectCutlistMode { get; init; }
    internal BatchCutlistUpload? OwnCutlistUpload { get; init; }
    internal UsedCutlistRatingContext? CutlistRating { get; init; }
    // Display-only history; never grants permission to send a server request.
    internal string? RatingHistoryKey { get; init; }
    internal bool CutlistAlreadyRated { get; init; }
    internal bool CutlistAlreadyUploaded { get; init; }
    internal string? AacRepairConsent { get; init; }
    internal string? TrackRecoveryConsent { get; init; }
    internal bool UseMp4BoxFallback { get; init; }
    internal bool PrepareVideo { get; init; }
    internal FrameTimeFallbackOffer? FrameTimeConsent { get; init; }
    internal BatchCutEditorSnapshot? EditorSnapshot { get; init; }
    internal Guid? PreviousJobId { get; init; }
    internal bool UseOutputDirectoryForTemp { get; init; }
    internal BatchCutDecision? PreparationDecision { get; init; }
}

internal enum BatchCutStatus { NotStarted, Running, Succeeded, DecisionRequired, Failed, Cancelled, Skipped }

internal sealed record BatchCutUpdate(int JobNumber, BatchCutStatus Status, CutProgressUpdate? Progress = null,
    BatchCutOutcome? Outcome = null);

internal sealed record BatchCutOutcome(
    BatchCutJob Job,
    BatchCutStatus Status,
    CutResult? Result,
    Exception? Error,
    IReadOnlyList<CutProgressUpdate> Protocol,
    BatchCutDecision? Decision = null,
    CutOutputIdentity? ReviewIdentity = null);

internal sealed record BatchAacRepair(string Evidence, string Description);
internal sealed record BatchAudioGap(int Count, decimal Milliseconds);

internal sealed record BatchCutDecision(string Diagnosis, IReadOnlyList<string> Options, bool CanChooseDifferentOutput = false,
    bool CanAuthorizeEac3Reencode = false, BatchAacRepair? AacRepair = null,
    bool CanUseMp4Box = false, string? VerifiedTracks = null, bool IsAudioDecision = false,
    IReadOnlyList<string>? UnavailableReasons = null, BatchAudioGap? AudioGap = null, bool CanUseOtrCanLight = false,
    string? LightFailureDiagnosis = null, AudioDecisionText? DialogText = null, FrameTimeFallbackOffer? FrameTimeOffer = null)
{
    internal bool IsRecoveryDecision => IsAudioDecision || FrameTimeOffer is not null;

    internal static Task<bool> ChooseFrameTimeAsync(FrameTimeFallbackOffer offer, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return Task.FromException<bool>(new BatchCutDecisionException(
            new(offer.Diagnosis, offer.Available ? [FrameTimeFallbackOffer.Warning] : [],
                CanUseMp4Box: offer.Available, UnavailableReasons: offer.Reason is { } reason ? [reason] : [],
                FrameTimeOffer: offer), offer.Failure));
    }

    internal static BatchCutDecision OutputExists(string path) =>
        new($"Der Zielname ist bereits belegt: {path}",
            ["Eine andere Ausgabedatei wählen.", "Die vorhandene Datei separat prüfen oder verschieben und den Auftrag erneut einreihen."],
            CanChooseDifferentOutput: true);

    internal static Task<AudioRecoveryChoice> ChooseAudioRecoveryAsync(BatchCutJob job, AudioRecoveryOffer offer,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (job.AacRepairConsent is { } consent && offer.Repair.IsAvailable && offer.RepairFailure is null &&
            string.Equals(offer.Repair.Evidence, consent, StringComparison.Ordinal))
            return Task.FromResult(AudioRecoveryChoice.RepairAacGaps);
        if (job.TrackRecoveryConsent is { } trackConsent &&
            string.Equals(TrackEvidence(offer), trackConsent, StringComparison.Ordinal))
            return Task.FromResult(AudioRecoveryChoice.RetainVerifiedTracks);

        var decision = FromAudioOffer(offer);
        return Task.FromException<AudioRecoveryChoice>(decision is null
            ? offer.Failure : new BatchCutDecisionException(decision, offer.Failure));
    }

    internal static BatchCutDecision? FromAudioOffer(AudioRecoveryOffer offer)
    {
        var options = new List<string>();
        var unavailable = new List<string>();
        if (offer.CanReencodeEac3)
            options.Add(AudioRecoveryOffer.Eac3ReencodeNotice);
        if (offer.Mp4BoxAvailable) options.Add(OtrCanMp4BoxFallbackCutService.Notice);
        else unavailable.Add(offer.Mp4BoxStatus);
        if (offer.CanUseOtrCanLight) options.Add(AudioRecoveryOffer.LightNotice);
        var repair = offer.Repair.IsAvailable && offer.Repair.Evidence is { } evidence && offer.RepairFailure is null
            ? new BatchAacRepair(evidence, offer.Repair.Description) : null;
        if (repair is not null) options.Add(repair.Description);
        else if (!offer.Failure.IsFromLight) unavailable.Add(offer.Repair.IsAvailable
            ? "Die AAC-Reparatur hat keinen erneut überprüfbaren Nachweis für Batch-CAN."
            : offer.RepairStatus);
        var tracks = TrackEvidence(offer);
        if (tracks is not null) options.Add(tracks);
        else if (offer.TrackStatus is { } trackStatus) unavailable.Add(trackStatus);
        if (offer.Failure.IsEac3PacketCopyRejected)
            options.Add("Behaltebereiche prüfen und den Auftrag mit passenden E-AC-3-Paketgrenzen neu vorbereiten.");
        var diagnosis = offer.Diagnosis;
        if (!string.Equals(diagnosis, offer.Failure.Message, StringComparison.Ordinal))
            diagnosis += Environment.NewLine + offer.Failure.Message;
        var gap = offer.Failure.Diagnostic is { Classification: "source_coverage_gap", SampleRate: > 0 } diagnostic &&
            diagnostic.Issues.Count > 0
            ? new BatchAudioGap(diagnostic.Issues.Count,
                diagnostic.Issues.Sum(issue => (decimal)issue.MissingSamples) * 1000 / diagnostic.SampleRate)
            : null;
        var dialogText = AudioDecisionText.FromOffer(offer);
        if (repair is null && offer.Repair.IsAvailable && !offer.Failure.IsFromLight)
            dialogText = dialogText with { RepairStatus = "Die AAC-Reparatur hat keinen erneut überprüfbaren Nachweis für Batch-CAN." };
        if (tracks is null && offer.TrackRecovery is { IsAvailable: true })
            dialogText = dialogText with { TrackStatus = "Spur-Abwahl nicht verfügbar. " + offer.TrackStatus };
        return new(diagnosis, options.AsReadOnly(), CanAuthorizeEac3Reencode: offer.CanReencodeEac3,
            AacRepair: repair, CanUseMp4Box: offer.Mp4BoxAvailable, VerifiedTracks: tracks, IsAudioDecision: true,
            UnavailableReasons: unavailable.AsReadOnly(), AudioGap: gap, CanUseOtrCanLight: offer.CanUseOtrCanLight,
            LightFailureDiagnosis: offer.Failure.IsFromLight ? diagnosis : null, DialogText: dialogText);
    }

    private static string? TrackEvidence(AudioRecoveryOffer offer) =>
        offer.TrackRecovery is { IsAvailable: true } track && offer.TrackRecoveryFailure is null &&
        offer.RepairFailure is null && offer.Eac3ReencodeFailure is null ? track.Description : null;
}

internal sealed class BatchCutDecisionException(BatchCutDecision decision, Exception? inner = null)
    : Exception(decision.Diagnosis, inner)
{
    internal BatchCutDecision Decision { get; } = decision;
}

/// <summary>Runs a prepared list serially, with a fresh engine and a separate protocol for each job.</summary>
internal sealed class SerialBatchCutQueue(Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine> createEngine)
{
    public async Task<IReadOnlyList<BatchCutOutcome>> RunAsync(
        IEnumerable<BatchCutJob> jobs,
        IProgress<BatchCutUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var pending = jobs.ToArray();
        var outcomes = new List<BatchCutOutcome>(pending.Length);
        for (var index = 0; index < pending.Length; index++)
        {
            var job = pending[index];
            var number = index + 1;
            if (cancellationToken.IsCancellationRequested)
            {
                outcomes.Add(new(job, BatchCutStatus.NotStarted, null, null, []));
                progress?.Report(new(number, BatchCutStatus.NotStarted));
                continue;
            }

            progress?.Report(new(number, BatchCutStatus.Running));
            var protocol = new JobProtocol(number, progress);
            CutResult? result = null;
            Exception? error = null;
            BatchCutDecision? decision = null;
            CutOutputIdentity? reviewIdentity = null;
            BatchCutStatus status;
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (job.PreparationOnly)
                    throw new InvalidOperationException("Dieser Auftrag enthält keinen ausführbaren Schnittplan.");
                var request = job.Request;
                if (!File.Exists(request.OriginalFilePath))
                    throw new FileNotFoundException($"Der Quellfilm ist nicht erreichbar: {request.OriginalFilePath}", request.OriginalFilePath);
                if (!File.Exists(request.SourceFilePath))
                    throw new FileNotFoundException($"Die Arbeitsdatei ist nicht erreichbar: {request.SourceFilePath}", request.SourceFilePath);
                job.EditorSnapshot?.Source.Verify(request.OriginalFilePath);
                if (request.OverwriteExistingOutput || File.Exists(request.OutputFilePath) ||
                    Directory.Exists(request.OutputFilePath))
                    throw new BatchCutDecisionException(BatchCutDecision.OutputExists(request.OutputFilePath));
                if (job.PreparationDecision is { } preparation)
                    throw new BatchCutDecisionException(preparation);

                var engine = createEngine(job, protocol);
                result = await engine.RunWithResultAsync(request, protocol, cancellationToken).ConfigureAwait(false);
                reviewIdentity = await CutReviewOutput.CaptureAsync(result, request.OutputFilePath).ConfigureAwait(false);
                status = BatchCutStatus.Succeeded;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                status = BatchCutStatus.Cancelled;
            }
            catch (BatchCutDecisionException pendingDecision)
            {
                decision = pendingDecision.Decision;
                if (pendingDecision.InnerException is { } diagnosis)
                    protocol.Report(new(CutProgressKind.Output, diagnosis.ToString()));
                status = BatchCutStatus.DecisionRequired;
            }
            catch (IOException failure) when (IsOutputCollision(failure, job.Request.OutputFilePath))
            {
                decision = BatchCutDecision.OutputExists(job.Request.OutputFilePath);
                protocol.Report(new(CutProgressKind.Output, failure.ToString()));
                status = BatchCutStatus.DecisionRequired;
            }
            catch (Exception failure)
            {
                error = failure;
                status = BatchCutStatus.Failed;
            }

            var outcome = new BatchCutOutcome(job, status, result, error, protocol.Snapshot(), decision, reviewIdentity);
            outcomes.Add(outcome);
            progress?.Report(new(number, status, Outcome: outcome));
        }

        return outcomes.AsReadOnly();
    }

    private static bool IsOutputCollision(IOException failure, string path) =>
        (File.Exists(path) || Directory.Exists(path)) &&
        ((failure.HResult & 0xffff) is 80 or 183 ||
         failure.Message.StartsWith("Die Zieldatei existiert bereits:", StringComparison.Ordinal) ||
         failure.Message == "Die Ausgabedatei existiert bereits.");

    private sealed class JobProtocol(int jobNumber, IProgress<BatchCutUpdate>? progress) : IProgress<CutProgressUpdate>
    {
        private readonly List<CutProgressUpdate> _updates = [];

        public void Report(CutProgressUpdate update)
        {
            lock (_updates) _updates.Add(update);
            progress?.Report(new(jobNumber, BatchCutStatus.Running, update));
        }

        public IReadOnlyList<CutProgressUpdate> Snapshot()
        {
            lock (_updates) return Array.AsReadOnly(_updates.ToArray());
        }
    }
}

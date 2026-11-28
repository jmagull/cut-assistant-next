using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.App.Services;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record BatchCutJob(CutEngineKind Engine, CutRequest Request)
{
    internal Guid Id { get; } = Guid.NewGuid();
    internal CutEditingMode EditingMode { get; init; }
    internal string? SavedCutlistPath { get; init; }
    internal BatchCutlistUpload? OwnCutlistUpload { get; init; }
    internal UsedCutlistRatingContext? CutlistRating { get; init; }
    internal string? AacRepairConsent { get; init; }
    internal bool UseOutputDirectoryForTemp { get; init; }
    internal BatchCutDecision? PreparationDecision { get; init; }
}

internal enum BatchCutStatus { NotStarted, Running, Succeeded, DecisionRequired, Failed, Cancelled }

internal sealed record BatchCutUpdate(int JobNumber, BatchCutStatus Status, CutProgressUpdate? Progress = null,
    BatchCutOutcome? Outcome = null);

internal sealed record BatchCutOutcome(
    BatchCutJob Job,
    BatchCutStatus Status,
    CutResult? Result,
    Exception? Error,
    IReadOnlyList<CutProgressUpdate> Protocol,
    BatchCutDecision? Decision = null);

internal sealed record BatchAacRepair(string Evidence, string Description);

internal sealed record BatchCutDecision(string Diagnosis, IReadOnlyList<string> Options, bool CanChooseDifferentOutput = false,
    bool CanAuthorizeEac3Reencode = false, BatchAacRepair? AacRepair = null)
{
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

        var decision = FromAudioOffer(offer);
        return Task.FromException<AudioRecoveryChoice>(decision is null
            ? offer.Failure : new BatchCutDecisionException(decision, offer.Failure));
    }

    internal static BatchCutDecision? FromAudioOffer(AudioRecoveryOffer offer)
    {
        var options = new List<string>();
        if (offer.CanReencodeEac3)
            options.Add("E-AC-3-Neukodierung bestätigen und mit unveränderten Behaltebereichen erneut einreihen.");
        if (offer.Mp4BoxAvailable) options.Add("Im Einzelschnitt einen vollständigen Neustart mit MP4Box bestätigen.");
        var repair = offer.Repair.IsAvailable && offer.Repair.Evidence is { } evidence && offer.RepairFailure is null
            ? new BatchAacRepair(evidence, offer.Repair.Description) : null;
        if (repair is not null)
            options.Add("AAC-Zeitlücken reparieren (experimentell) und erneut einreihen.");
        else if (offer.Repair.IsAvailable)
            options.Add("Im Einzelschnitt die experimentelle AAC-Reparatur erneut prüfen und bestätigen.");
        if (offer.TrackRecovery?.Restart is not null) options.Add("Im Einzelschnitt die geprüften Resttonspuren wählen.");
        if (offer.Failure.IsEac3PacketCopyRejected)
            options.Add("Behaltebereiche prüfen und den Auftrag mit passenden E-AC-3-Paketgrenzen neu vorbereiten.");
        return options.Count == 0 ? null : new(offer.Diagnosis, options.AsReadOnly(),
            CanAuthorizeEac3Reencode: offer.CanReencodeEac3, AacRepair: repair);
    }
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
            BatchCutStatus status;
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var request = job.Request;
                if (!File.Exists(request.OriginalFilePath))
                    throw new FileNotFoundException($"Der Quellfilm ist nicht erreichbar: {request.OriginalFilePath}", request.OriginalFilePath);
                if (!File.Exists(request.SourceFilePath))
                    throw new FileNotFoundException($"Die Arbeitsdatei ist nicht erreichbar: {request.SourceFilePath}", request.SourceFilePath);
                if (request.OverwriteExistingOutput || File.Exists(request.OutputFilePath) ||
                    Directory.Exists(request.OutputFilePath))
                    throw new BatchCutDecisionException(BatchCutDecision.OutputExists(request.OutputFilePath));
                if (job.PreparationDecision is { } preparation)
                    throw new BatchCutDecisionException(preparation);

                var engine = createEngine(job, protocol);
                result = await engine.RunWithResultAsync(request, protocol, cancellationToken).ConfigureAwait(false);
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

            var outcome = new BatchCutOutcome(job, status, result, error, protocol.Snapshot(), decision);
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

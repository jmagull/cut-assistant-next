using System.IO;
using CutAssistantNext.Core.Cutting;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record BatchCutJob(CutEngineKind Engine, CutRequest Request);

internal enum BatchCutStatus { NotStarted, Running, Succeeded, Failed, Cancelled }

internal sealed record BatchCutUpdate(int JobNumber, BatchCutStatus Status, CutProgressUpdate? Progress = null);

internal sealed record BatchCutOutcome(
    BatchCutJob Job,
    BatchCutStatus Status,
    CutResult? Result,
    Exception? Error,
    IReadOnlyList<CutProgressUpdate> Protocol);

/// <summary>Runs a prepared list serially, with a fresh engine and a separate protocol for each job.</summary>
internal sealed class SerialBatchCutQueue(Func<CutEngineKind, IProgress<CutProgressUpdate>, ICutEngine> createEngine)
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
            BatchCutStatus status;
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var request = job.Request;
                if (request.OverwriteExistingOutput || File.Exists(request.OutputFilePath) ||
                    Directory.Exists(request.OutputFilePath))
                    throw new IOException($"Der Batch-Auftrag kann die Ausgabe nicht überschreiben: {request.OutputFilePath}");

                var engine = createEngine(job.Engine, protocol);
                result = await engine.RunWithResultAsync(request, protocol, cancellationToken).ConfigureAwait(false);
                status = BatchCutStatus.Succeeded;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                status = BatchCutStatus.Cancelled;
            }
            catch (Exception failure)
            {
                error = failure;
                status = BatchCutStatus.Failed;
            }

            outcomes.Add(new(job, status, result, error, protocol.Snapshot()));
            progress?.Report(new(number, status));
        }

        return outcomes.AsReadOnly();
    }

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

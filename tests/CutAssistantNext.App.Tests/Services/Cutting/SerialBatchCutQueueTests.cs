using System.IO;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class SerialBatchCutQueueTests
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"can-batch-{Guid.NewGuid():N}");

    [Fact]
    public async Task WaitsForFirstJobAndKeepsTheRequestsPresentAtStart()
    {
        var firstEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sourceSegments = new[] { new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(2)) };
        var first = Job("first", sourceSegments);
        var second = Job("second", sourceSegments) with { Engine = CutEngineKind.OtrCan };
        var jobs = new[] { first, second };
        var started = new List<CutEngineKind>();
        var queue = new SerialBatchCutQueue((kind, _) =>
        {
            started.Add(kind);
            return new TestEngine(async (request, log, _) =>
            {
                log?.Report(new(CutProgressKind.Output, Path.GetFileName(request.OutputFilePath)));
                if (request == first.Request)
                {
                    firstEntered.TrySetResult();
                    await releaseFirst.Task;
                }
            });
        });
        var run = queue.RunAsync(jobs);
        await firstEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        try
        {
            Assert.Equal([CutEngineKind.Mp4Box], started);
            jobs[1] = Job("replacement", sourceSegments);
            sourceSegments[0] = new(TimeSpan.Zero, TimeSpan.FromSeconds(7));
        }
        finally
        {
            releaseFirst.TrySetResult();
        }

        var outcomes = await run;
        Assert.Equal([CutEngineKind.Mp4Box, CutEngineKind.OtrCan], started);
        Assert.All(outcomes, outcome => Assert.Equal(BatchCutStatus.Succeeded, outcome.Status));
        Assert.Same(second, outcomes[1].Job);
        Assert.Equal(TimeSpan.FromSeconds(2), outcomes[1].Result!.Timeline.Duration);
        Assert.Equal("first.mp4", Assert.Single(outcomes[0].Protocol).Message);
        Assert.Equal("second.mp4", Assert.Single(outcomes[1].Protocol).Message);
    }

    [Fact]
    public async Task ReportsFirstFailureAndRunsSecondJobThroughTheChosenEngine()
    {
        var first = Job("bad");
        var second = Job("good") with { Engine = CutEngineKind.OtrCan };
        var failure = new IOException("First job failed.");
        var events = new List<BatchCutUpdate>();
        var queue = new SerialBatchCutQueue((kind, _) => new TestEngine((request, log, _) =>
        {
            Assert.Equal(request == first.Request ? CutEngineKind.Mp4Box : CutEngineKind.OtrCan, kind);
            log?.Report(new(CutProgressKind.Output, Path.GetFileName(request.OutputFilePath)));
            return request == first.Request ? Task.FromException(failure) : Task.CompletedTask;
        }));

        var outcomes = await queue.RunAsync([first, second], new InlineProgress(events.Add));

        Assert.Equal(BatchCutStatus.Failed, outcomes[0].Status);
        Assert.Same(failure, outcomes[0].Error);
        Assert.Equal("bad.mp4", Assert.Single(outcomes[0].Protocol).Message);
        Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);
        Assert.Equal(second.Request.OutputFilePath, outcomes[1].Result!.OutputFilePath);
        Assert.Equal([first, second], outcomes.Select(outcome => outcome.Job));
        Assert.Contains(events, e => e.JobNumber == 1 && e.Status == BatchCutStatus.Failed);
        Assert.Contains(events, e => e.JobNumber == 2 && e.Progress?.Message == "good.mp4");
    }

    [Fact]
    public async Task CancellationInterruptsCurrentJobAndNeverStartsTheNext()
    {
        using var cancellation = new CancellationTokenSource();
        var calls = 0;
        var queue = new SerialBatchCutQueue((_, _) => new TestEngine((_, _, token) =>
        {
            calls++;
            cancellation.Cancel();
            return Task.FromCanceled(token);
        }));

        var outcomes = await queue.RunAsync([Job("first"), Job("second")], cancellationToken: cancellation.Token);

        Assert.Equal(1, calls);
        Assert.Equal(BatchCutStatus.Cancelled, outcomes[0].Status);
        Assert.Equal(BatchCutStatus.NotStarted, outcomes[1].Status);
        Assert.Null(outcomes[1].Result);
    }

    [Fact]
    public async Task ExistingDestinationAndOverwriteFlagAreRejectedBeforeEngineCreation()
    {
        var first = Job("present");
        var second = Job("absent", overwrite: true);
        Directory.CreateDirectory(_root);
        File.WriteAllText(first.Request.OutputFilePath, "unchanged");
        try
        {
            var calls = 0;
            var queue = new SerialBatchCutQueue((_, _) =>
            {
                calls++;
                return new TestEngine((_, _, _) => Task.CompletedTask);
            });
            var outcomes = await queue.RunAsync([first, second]);
            Assert.Equal(0, calls);
            Assert.All(outcomes, outcome =>
            {
                Assert.Equal(BatchCutStatus.Failed, outcome.Status);
                Assert.IsType<IOException>(outcome.Error);
            });
            Assert.Equal("unchanged", File.ReadAllText(first.Request.OutputFilePath));
            Assert.False(File.Exists(second.Request.OutputFilePath));
        }
        finally
        {
            File.Delete(first.Request.OutputFilePath);
            Directory.Delete(_root);
        }
    }

    private BatchCutJob Job(string name, KeepSegment[]? segments = null, bool overwrite = false) =>
        new(CutEngineKind.Mp4Box, new(Path.Combine(_root, "input.mp4"), Path.Combine(_root, name + ".mp4"),
            segments ?? [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25, overwrite, workingDirectory: _root));

    private sealed class TestEngine(Func<CutRequest, IProgress<CutProgressUpdate>?, CancellationToken, Task> run) : ICutEngine
    {
        public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
            run(request, progress, cancellationToken);
    }

    private sealed class InlineProgress(Action<BatchCutUpdate> report) : IProgress<BatchCutUpdate>
    {
        public void Report(BatchCutUpdate value) => report(value);
    }
}

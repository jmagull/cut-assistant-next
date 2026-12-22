using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class FrameTimeFallbackTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "can-frame-choice-" + Guid.NewGuid().ToString("N"));
    public FrameTimeFallbackTests() => Directory.CreateDirectory(_root);
    public void Dispose() => Directory.Delete(_root, true);

    private async Task<(CutRequest Request, OtrCanFrameTimeFailureException Failure)> Fixture(bool overwrite = false)
    {
        var source = Path.Combine(_root, "original.mp4");
        var target = Path.Combine(_root, "output.mp4");
        File.WriteAllText(source, "source");
        if (overwrite) File.WriteAllText(target, "previous output");
        var request = new CutRequest(source, target, [new(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(5))], 50, overwrite);
        var evidence = new FrameTimeFallbackEvidence(request, await CutOutputIdentityVerifier.ReadAsync(source, default),
            overwrite ? await CutOutputIdentityVerifier.ReadAsync(target, default) : null, false, "indexer", "timehash", "keyhash");
        return (request, new(true, new InvalidDataException("typed error", new FfmsAmbiguousTimecodeException(257, 5180000, 5180000)), evidence));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task OnlyExplicitAvailableChoiceStartsExactlyOnce(bool available, bool yes)
    {
        var (request, failure) = await Fixture();
        int creates = 0, choices = 0, runs = 0;
        var fallback = new FrameTimeFallback((_, _) => Task.FromResult<(bool, string?)>((available, null)),
            (_, _, _) => { creates++; return Task.FromResult<ICutEngine>(new Engine(r => { runs++; Assert.Same(request, r); })); });
        var call = () => fallback.DecideAsync(failure, request, (offer, _) =>
        {
            choices++;
            Assert.Equal(available, offer.Available);
            Assert.Contains("otr-can Light", offer.Title);
            return Task.FromResult(yes);
        }, null, default);
        if (!yes) await Assert.ThrowsAsync<OperationCanceledException>(call);
        else if (!available) await Assert.ThrowsAsync<InvalidOperationException>(call);
        else Assert.StartsWith("MP4Box-Fallback:", (await call()).Notice);
        Assert.Equal(1, choices);
        Assert.Equal(available && yes ? 1 : 0, runs);
        Assert.Equal(runs, creates);
        Assert.Equal("source", File.ReadAllText(request.OriginalFilePath));
    }

    [Theory]
    [InlineData("source", false)]
    [InlineData("target-appears", false)]
    [InlineData("target-changes", true)]
    [InlineData("tool-disappears", false)]
    public async Task RechecksAfterConsentAndDoesNotRunIfChanged(string change, bool overwrite)
    {
        var (request, failure) = await Fixture(overwrite);
        var checks = 0;
        var fallback = new FrameTimeFallback((_, _) => Task.FromResult<(bool, string?)>((++checks == 1 || change != "tool-disappears", null)),
            (_, _, _) => throw new Xunit.Sdk.XunitException("Motor must not start"));
        var error = await Record.ExceptionAsync(() => fallback.DecideAsync(failure, request, (_, _) =>
        {
            if (change == "source") File.WriteAllText(request.OriginalFilePath, "modified");
            else if (change.StartsWith("target")) File.WriteAllText(request.OutputFilePath, "different");
            return Task.FromResult(true);
        }, null, default));
        Assert.NotNull(error);
        Assert.IsNotType<Xunit.Sdk.XunitException>(error);
    }

    [Fact]
    public async Task BatchDecisionIsSpecificAndDoesNotStartAlternative()
    {
        var (request, failure) = await Fixture();
        var next = new CutRequest(request.OriginalFilePath, Path.Combine(_root, "other.mp4"), request.KeepSegments, 50);
        var first = new BatchCutJob(CutEngineKind.OtrCanLight, request);
        var second = new BatchCutJob(CutEngineKind.Mp4Box, next);
        var fallback = new FrameTimeFallback((_, _) => Task.FromResult<(bool, string?)>((true, null)),
            (_, _, _) => throw new Xunit.Sdk.XunitException("Batch must await consent"));
        var queue = new SerialBatchCutQueue((job, _) => job.Id == first.Id
            ? new FrameTimeDecisionEngine(new Engine(_ => throw failure), fallback, BatchCutDecision.ChooseFrameTimeAsync)
            : new Engine(r => File.WriteAllText(r.OutputFilePath, "other output")));
        var results = await queue.RunAsync([first, second]);
        Assert.Equal(BatchCutStatus.DecisionRequired, results[0].Status);
        Assert.Same(failure, results[0].Decision!.FrameTimeOffer!.Failure);
        Assert.False(results[0].Decision!.IsAudioDecision);
        Assert.Null(results[0].Result);
        Assert.Null(results[0].ReviewIdentity);
        Assert.False(File.Exists(request.OutputFilePath));
        Assert.Equal(BatchCutStatus.Succeeded, results[1].Status);
        Assert.Equal("other output", File.ReadAllText(next.OutputFilePath));
    }

    private sealed class Engine(Action<CutRequest> run) : ICutEngine
    {
        public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default)
        {
            run(request);
            return Task.CompletedTask;
        }
    }
}

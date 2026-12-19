using System.IO;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Serialization;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class SerialBatchCutQueueTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"can-batch-{Guid.NewGuid():N}");

    public SerialBatchCutQueueTests()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Path.Combine(_root, "input.mp4"), "Schnittquelle");
    }

    public void Dispose()
    {
        File.Delete(Path.Combine(_root, "input.mp4"));
        Directory.Delete(_root);
    }

    [Theory]
    [InlineData(CutEngineKind.OtrCan)]
    [InlineData(CutEngineKind.OtrCanLight)]
    public async Task WaitsForFirstJobAndKeepsTheRequestsPresentAtStart(CutEngineKind secondEngine)
    {
        var firstEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sourceSegments = new[] { new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(2)) };
        var first = Job("first", sourceSegments);
        var second = Job("second", sourceSegments) with { Engine = secondEngine };
        var jobs = new[] { first, second };
        var started = new List<CutEngineKind>();
        var queue = new SerialBatchCutQueue((job, _) =>
        {
            started.Add(job.Engine);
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
        Assert.Equal([CutEngineKind.Mp4Box, secondEngine], started);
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
        var queue = new SerialBatchCutQueue((job, _) => new TestEngine((request, log, _) =>
        {
            Assert.Equal(request == first.Request ? CutEngineKind.Mp4Box : CutEngineKind.OtrCan, job.Engine);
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
    public async Task ExistingDestinationAndOverwriteFlagRequireAnExplicitDecisionWithoutStartingAnEngine()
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
                Assert.Equal(BatchCutStatus.DecisionRequired, outcome.Status);
                Assert.Null(outcome.Error);
                Assert.True(outcome.Decision!.CanChooseDifferentOutput);
            });
            Assert.Equal("unchanged", File.ReadAllText(first.Request.OutputFilePath));
            Assert.False(File.Exists(second.Request.OutputFilePath));
        }
        finally
        {
            File.Delete(first.Request.OutputFilePath);
        }
    }

    [Fact]
    public async Task AacGapWithAvailableAlternativesStopsThatJobAndContinuesWithTheNext()
    {
        var first = Job("gap") with { Engine = CutEngineKind.OtrCan };
        var second = Job("next");
        var diagnostic = new OtrCanAudioDiagnostic(1, "source_coverage_gap", 1, "aac", 48000,
            96000, 95488, [new("internal_gap", 1, 4096, 4608, 512)], "");
        var media = new MediaAnalysisResult("mp4", "MP4", null, TimeSpan.FromSeconds(2), [],
            [new(1, "aac", null, 48000, 2, "stereo")]);
        var failure = new OtrCanAudioFailureException(media, media, new InvalidOperationException("AAC gap"), diagnostic);
        await using var repair = new AacGapRepairOffer("AAC", (_, _, _) =>
            throw new InvalidOperationException("Reparatur darf nicht automatisch starten."), evidence: "source-and-plan");
        var offer = new AudioRecoveryOffer(failure, repair);
        var decision = BatchCutDecision.FromAudioOffer(offer);
        Assert.NotNull(decision);
        Assert.Equal("source-and-plan", decision.AacRepair?.Evidence);
        await Assert.ThrowsAsync<BatchCutDecisionException>(() => BatchCutDecision.ChooseAudioRecoveryAsync(first, offer, default));
        await Assert.ThrowsAsync<BatchCutDecisionException>(() => BatchCutDecision.ChooseAudioRecoveryAsync(
            first with { AacRepairConsent = "changed-plan" }, offer, default));
        Assert.Equal(AudioRecoveryChoice.RepairAacGaps, await BatchCutDecision.ChooseAudioRecoveryAsync(
            first with { AacRepairConsent = "source-and-plan" }, offer, default));
        await using var unavailable = new AacGapRepairOffer("Reparatur fehlgeschlagen");
        var failed = await Assert.ThrowsAsync<BatchCutDecisionException>(() => BatchCutDecision.ChooseAudioRecoveryAsync(
            first with { AacRepairConsent = "source-and-plan" }, offer with { Repair = unavailable, RepairFailure = "failed" }, default));
        Assert.Null(failed.Decision.AacRepair);
        var queue = new SerialBatchCutQueue((job, _) => new TestEngine((_, _, _) => job == first
            ? Task.FromException(new BatchCutDecisionException(decision, failure))
            : Task.CompletedTask));
        var outcomes = await queue.RunAsync([first, second]);
        Assert.Equal(BatchCutStatus.DecisionRequired, outcomes[0].Status);
        Assert.Null(outcomes[0].Error);
        Assert.Contains("AAC gap", Assert.Single(outcomes[0].Protocol).Message);
        Assert.Equal(2, outcomes[0].Decision!.Options.Count);
        Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Eac3PacketRejectionRequiresInterventionAndContinuesTheQueue(bool mp4BoxAvailable)
    {
        var first = Job("packet-boundary") with { Engine = CutEngineKind.OtrCan };
        var second = Job("aligned") with { Engine = CutEngineKind.OtrCan };
        var media = new MediaAnalysisResult("mp4", "MP4", null, TimeSpan.FromSeconds(2), [],
            [new(1, "eac3", null, 48000, 2, "stereo")]);
        var failure = new OtrCanAudioFailureException(media, media,
            new InvalidOperationException("[eac3-packet-copy-rejected-v1] Keep end falls inside a packet"));
        await using var unavailable = new AacGapRepairOffer("Nicht anwendbar");
        var decision = BatchCutDecision.FromAudioOffer(new(failure, unavailable, mp4BoxAvailable));
        Assert.NotNull(decision);
        var queue = new SerialBatchCutQueue((job, _) => new TestEngine((_, _, _) => job == first
            ? Task.FromException(new BatchCutDecisionException(decision, failure))
            : Task.CompletedTask));
        var outcomes = await queue.RunAsync([first, second]);
        Assert.Equal(BatchCutStatus.DecisionRequired, outcomes[0].Status);
        Assert.Contains("E-AC-3", outcomes[0].Decision!.Diagnosis);
        var choices = outcomes[0].Decision!.Options;
        Assert.Equal(mp4BoxAvailable ? 2 : 1, choices.Count);
        Assert.Contains(choices, choice => choice.Contains("E-AC-3-Paketgrenzen", StringComparison.Ordinal));
        Assert.Equal(mp4BoxAvailable, choices.Any(choice => choice.Contains("MP4Box", StringComparison.Ordinal)));
        Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);
    }

    [Fact]
    public async Task BatchSummaryUsesOnlyProvenSampleGapsAtTheDiagnosedSampleRate()
    {
        var media = new MediaAnalysisResult("mp4", "MP4", null, TimeSpan.FromSeconds(2), [],
            [new(1, "aac", null, 48000, 2, "stereo")]);
        var diagnostic = new OtrCanAudioDiagnostic(1, "source_coverage_gap", 1, "aac", 48000, 96000, 94872,
            [new("internal_gap", 1, 2000, 3128, 1128)], "Ursache unbekannt");
        var originalError = new InvalidOperationException("[audio-diagnostic-v1]");
        await using var repair = new AacGapRepairOffer("Nicht verfügbar.");
        var offer = new AudioRecoveryOffer(new(media, media, originalError, diagnostic), repair);
        Assert.Equal(new BatchAudioGap(1, 23.5m), BatchCutDecision.FromAudioOffer(offer)!.AudioGap);
        var unknown = diagnostic with { Classification = "unclassified", Issues = [] };
        Assert.Null(BatchCutDecision.FromAudioOffer(offer with
        {
            Failure = new(media, media, originalError, unknown),
        })!.AudioGap);
    }

    [Fact]
    public async Task VerifiedTracksNeedExplicitMatchingConsentAndUnavailableReasonsRemainVisible()
    {
        var job = Job("tracking");
        var media = new MediaAnalysisResult("mp4", "MP4", null, TimeSpan.FromSeconds(2), [],
            [new(1, "aac", null, 48000, 2, "stereo"), new(2, "aac", null, 48000, 2, "stereo")]);
        var failure = new OtrCanAudioFailureException(media, media, new InvalidOperationException("PCM assembly failed: gap"));
        await using var repair = new AacGapRepairOffer("Lücke liegt außerhalb des Verfahrens.");
        using var tracks = new AudioTrackRecoveryOffer("Fehlerhafte Tonspur: Spur 1. Verbleibende Tonspur(en): Spur 2.",
            _ => throw new InvalidOperationException("Die Vorprüfung führt keinen Schnitt aus."));
        var offer = new AudioRecoveryOffer(failure, repair, false, "Werkzeug nicht gefunden.", TrackRecovery: tracks);

        var pending = await Assert.ThrowsAsync<BatchCutDecisionException>(() =>
            BatchCutDecision.ChooseAudioRecoveryAsync(job, offer, default));
        Assert.False(pending.Decision.CanUseMp4Box);
        Assert.Equal(tracks.Description, pending.Decision.VerifiedTracks);
        Assert.Contains(pending.Decision.UnavailableReasons!, reason => reason.Contains("Werkzeug nicht gefunden"));
        Assert.Contains(pending.Decision.UnavailableReasons!, reason => reason.Contains("außerhalb des Verfahrens"));
        Assert.Equal(AudioRecoveryChoice.RetainVerifiedTracks, await BatchCutDecision.ChooseAudioRecoveryAsync(
            job with { TrackRecoveryConsent = tracks.Description }, offer, default));
        var changed = await Assert.ThrowsAsync<BatchCutDecisionException>(() => BatchCutDecision.ChooseAudioRecoveryAsync(
            job with { TrackRecoveryConsent = tracks.Description },
            offer with { TrackRecovery = new("Tonspur nicht eindeutig zuordenbar.") }, default));
        Assert.Null(changed.Decision.VerifiedTracks);
        Assert.Contains(changed.Decision.UnavailableReasons!, reason => reason.Contains("nicht eindeutig zuordenbar"));
    }

    [Fact]
    public async Task Eac3ConsentBelongsToRequeuedSnapshotAndDoesNotBlockOtherJobs()
    {
        var first = Job("requires-eac3-consent") with { Engine = CutEngineKind.OtrCan };
        var second = Job("independent") with { Engine = CutEngineKind.OtrCan };
        var media = new MediaAnalysisResult("mp4", "MP4", null, TimeSpan.FromSeconds(2), [],
            [new(1, "eac3", null, 48000, 2, "stereo")]);
        var failure = new OtrCanAudioFailureException(media, media,
            new InvalidOperationException("[eac3-reencode-required-v1] Partial packet"));
        await using var repair = new AacGapRepairOffer("Not applicable");
        var decision = BatchCutDecision.FromAudioOffer(new(failure, repair, Mp4BoxAvailable: false, CanReencodeEac3: true));
        Assert.NotNull(decision);
        var queue = new SerialBatchCutQueue((job, _) => new TestEngine((request, _, _) =>
            job.Id == first.Id && !request.AllowEac3Reencode
                ? Task.FromException(new BatchCutDecisionException(decision, failure))
                : Task.CompletedTask));

        var outcomes = await queue.RunAsync([first, second]);
        Assert.Equal(BatchCutStatus.DecisionRequired, outcomes[0].Status);
        Assert.True(outcomes[0].Decision!.CanAuthorizeEac3Reencode);
        Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);

        var confirmed = first with { Request = first.Request.WithEac3ReencodeConsent() };
        Assert.Equal(BatchCutStatus.Succeeded, Assert.Single(await queue.RunAsync([confirmed])).Status);
        Assert.False(first.Request.AllowEac3Reencode);
        Assert.False(second.Request.AllowEac3Reencode);
    }

    [Fact]
    public async Task AviRequiringPreparationGivesAnIndividualCutInstructionAndDoesNotBlockNextJob()
    {
        var duration = TimeSpan.FromSeconds(10);
        var avi = new MediaAnalysisResult("avi", "AVI", null, duration,
            [new(0, "h264", null, 720, 576, null, null, 25, null)], []);
        var first = Job("avi") with
        {
            Engine = CutEngineKind.OtrCan,
            PreparationDecision = MainWindow.GetBatchPreparationDecision(CutEngineKind.OtrCan, avi, new(duration)),
        };
        var second = Job("next");
        var queue = new SerialBatchCutQueue((job, _) =>
        {
            Assert.Same(second, job);
            return new TestEngine((_, _, _) => Task.CompletedTask);
        });

        var outcomes = await queue.RunAsync([first, second]);

        Assert.Equal(BatchCutStatus.DecisionRequired, outcomes[0].Status);
        Assert.Null(outcomes[0].Error);
        var decision = Assert.IsType<BatchCutDecision>(outcomes[0].Decision);
        Assert.Contains("Nicht für den Batch-Betrieb geeignet", decision.Diagnosis);
        Assert.Contains("bestätigungspflichtige Video- oder Tonvorbereitung", decision.Diagnosis);
        Assert.Equal("Bitte den Film im normalen CAN-Einzelschnitt selbst schneiden.", Assert.Single(decision.Options));
        Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);
    }

    [Fact]
    public async Task DeletedCutlistDoesNotAffectTheResolvedCutRequest()
    {
        Directory.CreateDirectory(_root);
        var cutlist = Path.Combine(_root, "source.cutlist");
        try
        {
            await File.WriteAllTextAsync(cutlist, """
                [General]
                NoOfCuts=1
                FramesPerSecond=25
                [Cut0]
                Start=1
                Duration=2
                [Info]
                RatingByAuthor=0
                """);
            var document = CutlistParser.Parse(await File.ReadAllTextAsync(cutlist));
            var plan = CutlistCutPlanBuilder.Build(document, TimeSpan.FromSeconds(5));
            var cut = Job("snapshot");
            var snapshot = CutRequestFactory.Create(cut.Request.OriginalFilePath, cut.Request.OutputFilePath, plan, 25);
            File.Delete(cutlist);
            var queue = new SerialBatchCutQueue((_, _) => new TestEngine((request, _, _) =>
            {
                var segment = Assert.Single(request.KeepSegments);
                Assert.Equal(TimeSpan.FromSeconds(1), segment.Start);
                Assert.Equal(TimeSpan.FromSeconds(3), segment.End);
                return Task.CompletedTask;
            }));
            Assert.Equal(BatchCutStatus.Succeeded, Assert.Single(await queue.RunAsync([cut with { Request = snapshot }])).Status);
        }
        finally
        {
            File.Delete(cutlist);
        }
    }

    [Fact]
    public async Task MissingSourceIsTechnicalEvenIfOutputExistsAndDoesNotStopOtherJobs()
    {
        var template = Job("missing");
        var missing = new CutRequest(Path.Combine(_root, "deleted.mp4"), template.Request.OutputFilePath,
            template.Request.KeepSegments);
        File.WriteAllText(missing.OutputFilePath, "unverändert");
        try
        {
            var next = Job("next");
            var queue = new SerialBatchCutQueue((job, _) =>
            {
                Assert.Same(next, job);
                return new TestEngine((_, _, _) => Task.CompletedTask);
            });
            var outcomes = await queue.RunAsync([template with { Request = missing }, next]);
            Assert.Equal(BatchCutStatus.Failed, outcomes[0].Status);
            Assert.IsType<FileNotFoundException>(outcomes[0].Error);
            Assert.Null(outcomes[0].Decision);
            Assert.Equal(BatchCutStatus.Succeeded, outcomes[1].Status);
            Assert.Equal("unverändert", File.ReadAllText(missing.OutputFilePath));
        }
        finally { File.Delete(missing.OutputFilePath); }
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

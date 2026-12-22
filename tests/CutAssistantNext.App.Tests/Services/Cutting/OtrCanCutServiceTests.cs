using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Media.Tools;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class OtrCanCutServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"can-otr-job-{Guid.NewGuid():N}");
    private readonly OtrCanToolPaths _tools;
    public OtrCanCutServiceTests()
    {
        Directory.CreateDirectory(_root);
        string Tool(string name) { var p = Path.Combine(_root, name); File.WriteAllText(p, "tool"); return p; }
        _tools = new(Tool("engine.exe"), Tool("indexer.exe"), Tool("ffmpeg.exe"), Tool("ffprobe.exe"));
    }
    public void Dispose() => Directory.Delete(_root, true);
    private static MediaAnalysisResult Analysis(int audioCount = 2, string format = "mp4") => new(format, format, 100, TimeSpan.FromSeconds(30),
        [new(0, "h264", null, 320, 180, null, null, 25, null)],
        Enumerable.Range(1, audioCount).Select(i => new AudioStreamInfo(i, "aac", null, 48000, 2, "stereo")).ToArray());
    private CutRequest Request(bool overwrite = false)
    {
        var source = Path.Combine(_root, "original.avi");
        File.WriteAllText(source, "original");
        return new(source, Path.Combine(_root, "final.mp4"),
            [new(TimeSpan.FromSeconds(.12), TimeSpan.FromSeconds(1.16)), new(TimeSpan.FromSeconds(2.04), TimeSpan.FromSeconds(.68))],
            overwriteExistingOutput: overwrite);
    }
    private OtrCanCutService Service(FakeRunner runner, Func<string, CancellationToken, Task<MediaAnalysisResult>>? analyze = null) =>
        new(_tools, runner, analyze ?? ((_, _) => Task.FromResult(Analysis())));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PacketCopyModeUsesCommonEngineWithoutAudioRecovery(bool copyAudioPackets)
    {
        var request = Request();
        var runner = new FakeRunner();
        var engine = new OtrCanCutService(_tools, runner, (_, _) => Task.FromResult(Analysis()),
            copyAudioPackets: copyAudioPackets);

        var result = await engine.RunWithResultAsync(request);

        var arguments = runner.Calls[1].Args;
        Assert.Equal(copyAudioPackets, arguments.Contains("--copy-audio-packets"));
        Assert.DoesNotContain("--allow-eac3-reencode", arguments);
        if (copyAudioPackets)
            Assert.StartsWith("otr-can Light", result.Notice);
        else
            Assert.Null(result.Notice);
        Assert.Equal("complete", File.ReadAllText(request.OutputFilePath));
    }

    [Fact]
    public async Task IndexesExactlyOnceUsesOriginalAndExplicitToolsPublishesAndCleans()
    {
        var request = Request();
        var runner = new FakeRunner();
        ICutEngine engine = Service(runner);
        var result = await engine.RunWithResultAsync(request);
        Assert.Equal(CutReviewTimingKind.Planned, result.TimingKind);
        Assert.Equal(TimeSpan.FromSeconds(1.16), Assert.Single(result.Timeline.Transitions));
        Assert.Equal(TimeSpan.FromSeconds(1.84), result.Timeline.Duration);
        Assert.Equal(2, runner.Calls.Count);
        Assert.Equal(["-c", "-k", request.OriginalFilePath], runner.Calls[0].Args.Take(3));
        var args = runner.Calls[1].Args;
        Assert.Equal(request.OriginalFilePath, Value(args, "--input"));
        Assert.Equal(runner.Calls[0].Args[3], Value(args, "--index"));
        var nativeWork = Value(args, "--temp-dir");
        var pendingOutput = Value(args, "--output");
        Assert.Equal(Path.GetDirectoryName(nativeWork), Path.GetDirectoryName(pendingOutput));
        Assert.NotEqual(nativeWork, Path.GetDirectoryName(pendingOutput));
        Assert.Equal(_tools.Ffmpeg, Value(args, "--ffmpeg"));
        Assert.Equal(_tools.Ffprobe, Value(args, "--ffprobe"));
        Assert.Equal("times:[00:00:00.1200000,00:00:01.2800000][00:00:02.0400000,00:00:02.7200000]", Value(args, "--cutlist"));
        Assert.Equal("complete", File.ReadAllText(request.OutputFilePath));
        Assert.Equal("original", File.ReadAllText(request.OriginalFilePath));
        Assert.Empty(Directory.GetDirectories(_root));
        Assert.Empty(Directory.GetFiles(_root, ".can-otr-*"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HonorsOverwriteConsentAndPreservesTargetUntilValidated(bool overwrite)
    {
        var request = Request(overwrite);
        File.WriteAllText(request.OutputFilePath, "existing");
        var runner = new FakeRunner { OnEngine = () => Assert.Equal("existing", File.ReadAllText(request.OutputFilePath)) };
        if (overwrite)
        {
            await Service(runner).RunAsync(request);
            Assert.Equal("complete", File.ReadAllText(request.OutputFilePath));
        }
        else
        {
            await Assert.ThrowsAsync<IOException>(() => Service(runner).RunAsync(request));
            Assert.Empty(runner.Calls);
            Assert.Equal("existing", File.ReadAllText(request.OutputFilePath));
        }
    }

    [Theory]
    [InlineData("index")]
    [InlineData("engine")]
    [InlineData("cancel")]
    [InlineData("audio")]
    [InlineData("container")]
    [InlineData("late-target")]
    public async Task FailureOrCancellationPreservesOriginalAndExistingOutputAndCleans(string failure)
    {
        var request = Request(overwrite: true);
        if (failure != "late-target") File.WriteAllText(request.OutputFilePath, "existing");
        var runner = new FakeRunner
        {
            FailIndex = failure == "index",
            FailEngine = failure == "engine",
            Cancel = failure == "cancel",
            OnEngine = () => { if (failure == "late-target") File.WriteAllText(request.OutputFilePath, "existing"); }
        };
        var service = Service(runner, (path, _) => Task.FromResult(path == request.OriginalFilePath ? Analysis() :
            Analysis(failure == "audio" ? 1 : 2, failure == "container" ? "avi" : "mp4")));
        if (failure == "cancel") await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.RunAsync(request));
        else await Assert.ThrowsAnyAsync<Exception>(() => service.RunAsync(request));
        Assert.Equal("original", File.ReadAllText(request.OriginalFilePath));
        Assert.Equal("existing", File.ReadAllText(request.OutputFilePath));
        Assert.Empty(Directory.GetDirectories(_root));
        Assert.Empty(Directory.GetFiles(_root, ".can-otr-*"));
    }

    [Fact]
    public void KeepsCanTickPrecisionWithoutAddingFrameCorrections()
    {
        var request = new CutRequest(Path.Combine(_root, "in.mp4"), Path.Combine(_root, "out.mp4"),
            [new(TimeSpan.FromTicks(1), TimeSpan.FromMilliseconds(100))]);
        Assert.Equal("times:[00:00:00.0000001,00:00:00.1000001]", OtrCanCutService.BuildCutlist(request));
    }

    [Fact]
    public async Task IncompleteIndexNeverStartsEngineAndIsCleaned()
    {
        var request = Request();
        var runner = new FakeRunner { IncompleteIndex = true };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Service(runner).RunAsync(request));
        Assert.Single(runner.Calls);
        Assert.False(File.Exists(request.OutputFilePath));
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Fact]
    public async Task UnsupportedVideoLayoutIsRejectedBeforeIndexing()
    {
        var request = Request();
        var runner = new FakeRunner();
        var analysis = Analysis() with { VideoStreams = [new(1, "h264", null, 320, 180, null, null, 25, null)] };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Service(runner, (_, _) => Task.FromResult(analysis)).RunAsync(request));
        Assert.Empty(runner.Calls);
    }

    [Fact]
    public async Task MissingToolsAndPreCancellationDoNotIndex()
    {
        var request = Request();
        var runner = new FakeRunner();
        File.Delete(_tools.Ffmpeg);
        await Assert.ThrowsAsync<FileNotFoundException>(() => Service(runner).RunAsync(request));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service(runner).RunAsync(request, cancellationToken: new(true)));
        Assert.Empty(runner.Calls);
    }

    [Fact]
    public void NativeSelectionPreparesAviAndUsesSnapshot()
    {
        var native = new OtrCanSettings();
        var engine = Service(new());
        var factory = new ConfiguredCutEngineFactory(new ConfiguredMp4BoxCutServiceFactory(
            () => throw new InvalidOperationException("MP4 settings should not be read"), (_, _) => throw new InvalidOperationException()),
            settings => { Assert.Same(native, settings); return engine; });
        Assert.Same(engine, factory.Create(CutEngineKind.OtrCan, native));
        Assert.True(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCan, Analysis(format: "avi")));
        Assert.True(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.Mp4Box, Analysis(format: "avi")));
        Assert.False(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.Mp4Box, Analysis()));
    }

    [Fact]
    public async Task PreparedSourceIsAnalyzedIndexedOnceAndPassedWithoutChangingOriginalOrCuts()
    {
        var working = Path.Combine(_root, "working.mp4");
        File.WriteAllText(working, "copied streams");
        var request = Request().WithSourceFilePath(working);
        var analyzed = new List<string>();
        var runner = new FakeRunner();
        var service = Service(runner, (path, _) =>
        {
            analyzed.Add(path);
            return Task.FromResult(Analysis(format: path == request.OriginalFilePath ? "avi" : "mp4"));
        });
        await service.RunAsync(request);
        Assert.Equal(["-c", "-k", working], runner.Calls[0].Args.Take(3));
        Assert.Equal(working, Value(runner.Calls[1].Args, "--input"));
        Assert.Equal(OtrCanCutService.BuildCutlist(request), Value(runner.Calls[1].Args, "--cutlist"));
        Assert.Equal(request.OriginalFilePath, analyzed[0]);
        Assert.Equal(working, analyzed[1]);
        Assert.Equal("original", File.ReadAllText(request.OriginalFilePath));
        Assert.Equal("copied streams", File.ReadAllText(working));
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Fact]
    public async Task MissingPreparedSourceNeverIndexes()
    {
        var request = Request().WithSourceFilePath(Path.Combine(_root, "missing.mp4"));
        var runner = new FakeRunner();
        await Assert.ThrowsAsync<FileNotFoundException>(() => Service(runner).RunAsync(request));
        Assert.Empty(runner.Calls);
    }

    [Fact]
    public async Task Mp3CapabilityFailureStopsBeforeIndexing()
    {
        var request = Request();
        var runner = new FakeRunner();
        var mp3 = Analysis() with { AudioStreams = [new(1, "mp3", null, 48000, 2, "stereo")] };
        var service = new OtrCanCutService(_tools, runner, (_, _) => Task.FromResult(mp3),
            (requireMp3, _) => { Assert.True(requireMp3); throw new InvalidOperationException("Upgrade motor"); });
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RunAsync(request));
        Assert.Empty(runner.Calls);
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Fact]
    public void Mp3OutputRequiresAacButPreparedSourceMustStillContainMp3()
    {
        var mp3 = Analysis() with { AudioStreams = [new(1, "mp3", null, 48000, 2, "stereo")] };
        var aac = mp3 with { AudioStreams = [mp3.AudioStreams[0] with { CodecName = "aac" }] };
        OtrCanCutService.ValidateOutput(mp3, aac);
        Assert.Throws<InvalidOperationException>(() => OtrCanCutService.ValidateOutput(mp3, aac, allowMp3Conversion: false));
        Assert.Throws<InvalidOperationException>(() => OtrCanCutService.ValidateOutput(mp3, mp3));
        Assert.Throws<InvalidOperationException>(() => OtrCanCutService.ValidateOutput(aac,
            aac with { AudioStreams = [aac.AudioStreams[0] with { ChannelLayout = "mono" }] }));
    }

    [Fact]
    public void PreparationIsLimitedToAviH264WithVideoAtZeroForNativeMotor()
    {
        Assert.False(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCan, Analysis()));
        Assert.False(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCan, Analysis(format: "matroska")));
        Assert.False(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCan,
            Analysis(format: "avi") with { VideoStreams = [new(0, "mpeg4", null, 320, 180, null, null, 25, null)] }));
        Assert.False(ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCan,
            Analysis(format: "avi") with { VideoStreams = [new(1, "h264", null, 320, 180, null, null, 25, null)] }));
    }

    [Fact]
    public void ConfirmationExplainsSingleLossyEncodeWithoutChangingMp4BoxCopyPromise()
    {
        var mp3 = Analysis(format: "avi") with { AudioStreams = [new(1, "mp3", null, 48000, 2, "stereo")] };
        var message = VideoPreparation.ConfirmationText(CutEngineKind.OtrCan, mp3);
        Assert.Contains("ohne Neukodierung", message);
        Assert.Contains("einmal nach AAC-LC", message);
        Assert.Contains("verlustbehaftet", message);
        Assert.DoesNotContain("AAC", VideoPreparation.ConfirmationText(CutEngineKind.Mp4Box, mp3));
        Assert.False(VideoPreparation.ConvertsMp3(CutEngineKind.Mp4Box, mp3));
    }

    [Theory]
    [InlineData("avi", "0\n40\n40\n")]
    [InlineData("avi", "0\n80\n40\n")]
    [InlineData("mp4", "0\n40\n40\n")]
    [InlineData("mp4", "0\n80\n40\n")]
    [InlineData("avi", "NaN\n")]
    [InlineData("avi", "")]
    public async Task InvalidTimesPreventEngineStartPreserveFilesAndCleanWork(string format, string body)
    {
        var working = Path.Combine(_root, "working.mp4");
        File.WriteAllText(working, "prepared original");
        var request = Request(overwrite: true).WithSourceFilePath(working);
        File.WriteAllText(request.OutputFilePath, "existing");
        var runner = new FakeRunner { Timecodes = "# timecode format v2\n" + body };
        var updates = new List<CutProgressUpdate>();
        var service = Service(runner, (path, _) => Task.FromResult(Analysis(format: path == request.OriginalFilePath ? format : "mp4")));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RunAsync(request, new ImmediateProgress(updates)));

        Assert.Contains("OTR-CAN wurde nicht gestartet", error.Message);
        Assert.Contains("MP4Box", error.Message);
        Assert.Contains("Bild, Ton und Schnittübergänge", error.Message);
        Assert.IsType<InvalidDataException>(error.InnerException);
        Assert.Single(runner.Calls);
        Assert.Equal(_tools.Indexer, runner.Calls[0].Path);
        Assert.Equal(working, runner.Calls[0].Args[2]);
        Assert.Equal("original", File.ReadAllText(request.OriginalFilePath));
        Assert.Equal("prepared original", File.ReadAllText(working));
        Assert.Equal("existing", File.ReadAllText(request.OutputFilePath));
        Assert.Empty(Directory.GetDirectories(_root));
        Assert.Empty(Directory.GetFiles(_root, ".can-otr-*"));
        Assert.DoesNotContain(updates, update => update.Message.Contains("OTR-CAN schneidet"));
    }

    [Theory]
    [InlineData("0.00\n40.00\n80.00\n")]
    [InlineData("0.00\n20.00\n40.00\n")]
    public async Task ValidPreparedAviTimesStillAllowEngineStart(string body)
    {
        var working = Path.Combine(_root, "working.mp4");
        File.WriteAllText(working, "prepared original");
        var request = Request().WithSourceFilePath(working);
        var runner = new FakeRunner { Timecodes = "# timecode format v2\n" + body };
        var updates = new List<CutProgressUpdate>();
        var service = Service(runner, (path, _) => Task.FromResult(Analysis(format: path == request.OriginalFilePath ? "avi" : "mp4")));

        await service.RunAsync(request, new ImmediateProgress(updates));

        Assert.Equal(2, runner.Calls.Count);
        Assert.Equal(_tools.Engine, runner.Calls[1].Path);
        Assert.Equal("complete", File.ReadAllText(request.OutputFilePath));
        Assert.Contains(updates, update => update.Message.StartsWith("Bildzeiten geprüft:"));
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Theory]
    [InlineData("avi", true)]
    [InlineData("mp4", true)]
    [InlineData("avi", false)]
    [InlineData("mp4", false)]
    public async Task ObservedDuplicateAtFrame257StopsBothEnginesWithoutImplicitFallback(string format, bool copyAudioPackets)
    {
        var original = Path.Combine(_root, "original." + format);
        File.WriteAllText(original, "original");
        var source = format == "avi" ? Path.Combine(_root, "prepared.mp4") : original;
        if (source != original) File.WriteAllText(source, "prepared original");
        var target = Path.Combine(_root, "final.mp4");
        File.WriteAllText(target, "existing");
        // The observed error is outside the keep range; the whole index still must pass.
        var request = new CutRequest(original, target,
            [new(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(5))], 50,
            overwriteExistingOutput: true, sourceFilePath: source);
        var times = Enumerable.Range(1, 1500).Select(frame => frame switch
        {
            1 => 20,
            <= 250 => (frame + 2) * 20,
            <= 256 => (frame + 3) * 20,
            _ => (frame + 2) * 20
        }).Select(ms => ms.ToString(System.Globalization.CultureInfo.InvariantCulture));
        var runner = new FakeRunner { Timecodes = "# timecode format v2\n" + string.Join('\n', times) + "\n" };
        var service = new OtrCanCutService(_tools, runner, (path, _) => Task.FromResult(
            Analysis(format: path == original ? format : "mp4") with
            {
                VideoStreams = [new(0, "h264", null, 1280, 720, null, null, 50, null)],
                AudioStreams = [new(1, "mp3", null, 48000, 2, "stereo")]
            }), copyAudioPackets: copyAudioPackets);
        var wrapped = new OtrCanMp4BoxFallbackCutService(service,
            (_, _) => throw new InvalidOperationException("Unexpected MP4Box start"),
            (_, _) => throw new InvalidOperationException("Unexpected audio decision"), repair: null,
            availability: _ => throw new InvalidOperationException("Unexpected audio fallback preflight"));
        var updates = new List<CutProgressUpdate>();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            wrapped.RunAsync(request, new ImmediateProgress(updates)));

        const string expected = "Doppelte oder rückwärts laufende FFMS2-Bildzeit bei Bild 257 (Zeile 258).";
        Assert.Equal(expected, Assert.IsType<InvalidDataException>(error.InnerException).Message);
        Assert.Contains(updates, update => update.Message.Contains(expected));
        Assert.Single(runner.Calls);
        Assert.Equal(_tools.Indexer, runner.Calls[0].Path);
        Assert.Equal(source, runner.Calls[0].Args[2]);
        Assert.False(wrapped.UsedMp4Box);
        Assert.Equal("original", File.ReadAllText(original));
        if (source != original) Assert.Equal("prepared original", File.ReadAllText(source));
        Assert.Equal("existing", File.ReadAllText(target));
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Theory]
    [InlineData("avi", "0\n840\n880\n920\n")]
    [InlineData("mp4", "0\n840\n880\n920\n")]
    [InlineData("avi", "0\n40\n80\n160\n")]
    [InlineData("mp4", "0\n33.333\n66.666\n")]
    [InlineData("avi", "20.00\n53.3667\n100.5\n")]
    [InlineData("avi", "0\n")]
    public async Task UnsupportedCfrPreventsMotorEvenWithNominal50FpsMetadata(string format, string body)
    {
        var working = Path.Combine(_root, "working.mp4");
        File.WriteAllText(working, "prepared original");
        var request = Request(overwrite: true).WithSourceFilePath(working);
        File.WriteAllText(request.OutputFilePath, "existing");
        var runner = new FakeRunner { Timecodes = "# timecode format v2\n" + body };
        var updates = new List<CutProgressUpdate>();
        var service = Service(runner, (path, _) => Task.FromResult(Analysis(format: path == request.OriginalFilePath ? format : "mp4") with
        {
            VideoStreams = [new(0, "h264", null, 320, 180, null, null, 50, "tt")]
        }));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RunAsync(request, new ImmediateProgress(updates)));

        Assert.IsType<NotSupportedException>(error.InnerException);
        Assert.Contains("OTR-CAN wurde nicht gestartet", error.Message);
        Assert.Contains("konstante 25 oder 50", error.Message);
        Assert.Contains("MP4Box", error.Message);
        Assert.Single(runner.Calls);
        Assert.Equal(_tools.Indexer, runner.Calls[0].Path);
        Assert.Equal("existing", File.ReadAllText(request.OutputFilePath));
        Assert.Equal("original", File.ReadAllText(request.OriginalFilePath));
        Assert.Equal("prepared original", File.ReadAllText(working));
        Assert.Empty(Directory.GetDirectories(_root));
        Assert.Empty(Directory.GetFiles(_root, ".can-otr-*"));
        Assert.DoesNotContain(updates, u => u.Message.Contains("OTR-CAN schneidet"));
    }
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task CompleteAmbiguousIndexQualifiesOnlyBeforeMotorAndWithProof(bool light, bool invalidLater)
    {
        var file = Path.Combine(_root, "source.mp4");
        File.WriteAllText(file, "original");
        var request = new CutRequest(file, Path.Combine(_root, "final.mp4"),
            [new(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(5))], 50);
        var times = "# timecode format v2\n" + string.Join("\n", Enumerable.Range(0, 1500)
            .Select(i => (i + (i == 0 ? 1 : i >= 250 && i < 256 ? 3 : 2)) * 20)) + "\n";
        var runner = new FakeRunner
        {
            Timecodes = invalidLater ? times.Replace("20040\n", "invalid\n") : times,
            Keyframes = "# keyframe format v1\nfps 0\n0\n255\n505\n755\n1005\n1255\n"
        };
        var engine = new OtrCanCutService(_tools, runner,
            (_, _) => Task.FromResult(Analysis() with { Duration = TimeSpan.FromSeconds(30.04),
                VideoStreams = [new(0, "h264", null, 1280, 720, null, null, 50, null)] }),
            copyAudioPackets: light, frameTimePacketCounter: (_, _) =>
                Task.FromResult<IReadOnlyDictionary<int, long>>(new Dictionary<int, long> { [0] = 1500 }));
        if (invalidLater)
            await Assert.ThrowsAsync<InvalidOperationException>(() => engine.RunAsync(request));
        else
        {
            var failure = await Assert.ThrowsAsync<OtrCanFrameTimeFailureException>(() => engine.RunAsync(request));
            Assert.Equal(light, failure.FromLight);
            Assert.Equal(request.KeepSegments, failure.Evidence.OriginalRequest.KeepSegments);
            await failure.Evidence.VerifyAsync(request, default);
        }
        Assert.Single(runner.Calls);
        Assert.Empty(Directory.GetDirectories(_root));
        Assert.False(File.Exists(request.OutputFilePath));
        Assert.Equal("original", File.ReadAllText(file));
    }

    private sealed class ImmediateProgress(List<CutProgressUpdate> updates) : IProgress<CutProgressUpdate>
    {
        public void Report(CutProgressUpdate value) => updates.Add(value);
    }
    internal static string Value(string[] args, string flag) => args[Array.IndexOf(args, flag) + 1];
    private sealed class FakeRunner : ICutToolRunner
    {
        public List<(string Path, string[] Args)> Calls { get; } = [];
        public string Timecodes { get; init; } = "# timecode format v2\n0.00\n40.00\n80.00\n";
        public string Keyframes { get; init; } = "index";
        public bool FailIndex { get; init; }
        public bool IncompleteIndex { get; init; }
        public bool FailEngine { get; init; }
        public bool Cancel { get; init; }
        public Action? OnEngine { get; init; }
        public Task RunAsync(string path, IReadOnlyList<string> arguments, IProgress<CutProgressUpdate>? progress, CancellationToken token)
        {
            var args = arguments.ToArray();
            Calls.Add((path, args));
            if (Calls.Count == 1)
            {
                foreach (var suffix in new[] { "", "_track00.tc.txt", "_track00.kf.txt" }) File.WriteAllText(args[3] + suffix, suffix == "_track00.tc.txt" ? Timecodes : suffix == "_track00.kf.txt" ? Keyframes : "index");
                if (IncompleteIndex) File.Delete(args[3] + "_track00.kf.txt");
                if (FailIndex) throw new IOException("index failed");
            }
            else
            {
                OnEngine?.Invoke();
                File.WriteAllText(Value(args, "--output"), "complete");
                if (Cancel) throw new OperationCanceledException();
                if (FailEngine) throw new IOException("engine failed");
            }
            return Task.CompletedTask;
        }
    }
}

using CutAssistantNext.Core.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Cutting;
using CutAssistantNext.Media.Tools;
using System.IO;

namespace CutAssistantNext.App.Services.Cutting;

/// <summary>The cut command selects an engine independently of saved tool paths.</summary>
internal sealed class ConfiguredCutEngineFactory
{
    private readonly ConfiguredMp4BoxCutServiceFactory _mp4BoxFactory;
    private readonly Func<OtrCanSettings, ICutEngine> _otrCanFactory;
    private readonly Func<OtrCanAudioFailureException, CancellationToken, Task<bool>>? _confirmMp4BoxFallback;

    private readonly Func<AudioRecoveryOffer, CancellationToken, Task<AudioRecoveryChoice>>? _chooseAudioRecovery;

    public ConfiguredCutEngineFactory(ConfiguredMp4BoxCutServiceFactory mp4BoxFactory,
        Func<OtrCanSettings, ICutEngine>? otrCanFactory = null,
        Func<AacEmergencyOffer, CancellationToken, Task<AacEmergencyChoice?>>? confirmAudioFallback = null,
        Func<OtrCanAudioFailureException, CancellationToken, Task<bool>>? confirmMp4BoxFallback = null,
        Func<AudioRecoveryOffer, CancellationToken, Task<AudioRecoveryChoice>>? chooseAudioRecovery = null,
        FfmpegSettings? ffmpegSettings = null, bool captureBatchEvidence = false)
    {
        ArgumentNullException.ThrowIfNull(mp4BoxFactory);
        _mp4BoxFactory = mp4BoxFactory;
        _otrCanFactory = otrCanFactory ?? (native => CreateOtrCan(native,
            chooseAudioRecovery is null ? confirmAudioFallback : null, ffmpegSettings));
        _ffmpegSettings = ffmpegSettings;
        _confirmMp4BoxFallback = confirmMp4BoxFallback;
        _chooseAudioRecovery = chooseAudioRecovery;
        _captureBatchEvidence = captureBatchEvidence;
    }

    private readonly FfmpegSettings? _ffmpegSettings;
    private readonly bool _captureBatchEvidence;

    public ICutEngine Create(IProgress<CutProgressUpdate>? progress = null) =>
        _mp4BoxFactory.Create(progress);

    public ICutEngine Create(CutEngineKind kind, OtrCanSettings settings, IProgress<CutProgressUpdate>? progress = null) =>
        kind switch
        {
            CutEngineKind.Mp4Box => _mp4BoxFactory.Create(progress),
            CutEngineKind.OtrCan => CreateNativeWithFallback(settings, progress),
            CutEngineKind.OtrCanLight => CreateLight(settings),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

    private ICutEngine CreateLight(OtrCanSettings settings)
    {
        var (native, ffmpeg, paths) = ResolveNative(settings, _ffmpegSettings);
        return CreateLightWithFallback(native, ffmpeg, paths);
    }

    private ICutEngine CreateLightWithFallback(OtrCanSettings native, FfmpegSettings ffmpeg, OtrCanToolPaths paths)
    {
        var light = CreateCheckedOtrCan(native, ffmpeg, paths, copyAudioPackets: true);
        if (_chooseAudioRecovery is not null)
            return new OtrCanMp4BoxFallbackCutService(light, CreateMp4BoxFallbackAsync, _chooseAudioRecovery,
                repair: null, availability: _mp4BoxFactory.CheckAvailabilityAsync,
                trackRecovery: new OtrCanAudioTrackRecovery(paths, indices =>
                    CreateCheckedOtrCan(native, ffmpeg, paths, verifiedIndices: indices, copyAudioPackets: true)));
        return _confirmMp4BoxFallback is null ? light :
            new OtrCanMp4BoxFallbackCutService(light, CreateMp4BoxFallbackAsync, _confirmMp4BoxFallback);
    }

    private ICutEngine CreateNativeWithFallback(OtrCanSettings settings, IProgress<CutProgressUpdate>? progress)
    {
        var normal = _otrCanFactory(settings);
        if (_confirmMp4BoxFallback is null && _chooseAudioRecovery is null) return normal;
        if (_chooseAudioRecovery is not null)
        {
            var (native, ffmpeg, paths) = ResolveNative(settings, _ffmpegSettings);
            return new OtrCanMp4BoxFallbackCutService(normal, CreateMp4BoxFallbackAsync, _chooseAudioRecovery,
                new AacGapRepairService(paths, captureConsentEvidence: _captureBatchEvidence), _mp4BoxFactory.CheckAvailabilityAsync,
                new OtrCanAudioTrackRecovery(paths, indices => CreateCheckedOtrCan(native, ffmpeg, paths, verifiedIndices: indices)),
                async (failure, token) =>
                {
                    if (!failure.CanCopyAudioWithLight) return null;
                    var tools = await new OtrCanToolChecker().CheckAsync(native, ffmpeg, token, requireLight: true).ConfigureAwait(false);
                    return tools.All(tool => tool.IsAvailable)
                        ? CreateLightWithFallback(native, ffmpeg, paths)
                        : null;
                });
        }
        return new OtrCanMp4BoxFallbackCutService(normal, CreateMp4BoxFallbackAsync, _confirmMp4BoxFallback!);
    }

    internal ICutEngine CreateConfirmedMp4BoxFallback() => new ConfirmedMp4BoxFallback(CreateMp4BoxFallbackAsync);

    internal FrameTimeFallback CreateFrameTimeFallback()
    {
        var ffmpeg = _ffmpegSettings ?? new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
        return new FrameTimeFallback(async (evidence, token) =>
        {
            var available = await _mp4BoxFactory.CheckFrameTimeAvailabilityAsync(ffmpeg, evidence.NeedsPreparation, token).ConfigureAwait(false);
            if (!available.Available) return available;
            if (evidence.NeedsPreparation && !File.Exists(evidence.IndexerPath))
                return (false, "FFMS2 für die erneute Prüfung der AVI-Arbeitskopie fehlt.");
            var request = evidence.OriginalRequest;
            var bytes = new FileInfo(request.OriginalFilePath).Length;
            var estimate = CutStorageEstimate.Mp4Box(bytes);
            if (evidence.NeedsPreparation) estimate = estimate with { WorkingBytes = checked(estimate.WorkingBytes + bytes * 2) };
            var space = CutStoragePreflight.Check(request.WorkingDirectory ?? Path.GetDirectoryName(request.OutputFilePath)!,
                request.OutputFilePath, estimate, null);
            if (space.Working.AvailableBytes is null || space.Target.AvailableBytes is null)
                return (false, "Der freie Speicherplatz für die MP4Box-Alternative konnte nicht vollständig geprüft werden.");
            return space.LowSpace ? (false, "Nicht genügend freier Speicherplatz für die MP4Box-Alternative.") : available;
        }, async (evidence, progress, token) =>
        {
            var engine = await _mp4BoxFactory.CreateCheckedAsync(progress, token, toolSettings: ffmpeg,
                verifyTargetSnapshot: true, targetSnapshot: evidence.ExpectedTarget).ConfigureAwait(false);
            return evidence.NeedsPreparation ? CreatePreparedEngine(engine, ffmpeg, evidence) : engine;
        });
    }

    internal ICutEngine PrepareConfirmedBatchVideo(ICutEngine normal, CutEngineKind kind)
    {
        var ffmpeg = _ffmpegSettings ?? new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
        var resolver = new ToolPathResolver();
        var probe = resolver.Resolve(BundledToolKind.Ffprobe, ffmpeg.FfprobeExecutablePath);
        var encoder = resolver.Resolve(BundledToolKind.Ffmpeg, ffmpeg.FfmpegExecutablePath);
        return new PreparedBatchVideoEngine(normal, kind, new FfprobeRunner(probe).RunAsync,
            (input, output, analysis, progress, token) => VideoPreparation.PrepareAsync(input, output, analysis,
                encoder, probe, progress ?? new Progress<CutProgressUpdate>(), token),
            async token =>
            {
                var matching = await new FfmpegToolChecker().CheckAsync(ffmpeg, token).ConfigureAwait(false);
                if (!FfmpegToolChecker.IsMatchingPair(matching)) throw new InvalidOperationException("FFmpeg/ffprobe-Paar nicht verfügbar.");
                await new ToolFunctionChecks().EnsureNoKnownFailureAsync(ToolFunction.FfmpegStreamcopy, [encoder, probe], token).ConfigureAwait(false);
            });
    }

    private async Task<ICutEngine> CreateMp4BoxFallbackAsync(IProgress<CutProgressUpdate>? reporter, CancellationToken token)
    {
        var alternative = await _mp4BoxFactory.CreateCheckedAsync(reporter, token, toolSettings: _ffmpegSettings).ConfigureAwait(false);
        var ffmpeg = _ffmpegSettings ?? new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
        return CreatePreparedEngine(alternative, ffmpeg);
    }

    private static ICutEngine CreatePreparedEngine(ICutEngine alternative, FfmpegSettings ffmpeg, FrameTimeFallbackEvidence? frameTime = null)
    {
        var resolver = new ToolPathResolver();
        var ffmpegPath = resolver.Resolve(BundledToolKind.Ffmpeg, ffmpeg.FfmpegExecutablePath);
        var ffprobePath = resolver.Resolve(BundledToolKind.Ffprobe, ffmpeg.FfprobeExecutablePath);
        return new Mp4BoxFallbackPreparation(alternative, new FfprobeRunner(ffprobePath).RunAsync,
            async (input, output, analysis, updates, cancellation) =>
            {
                var reporter = updates ?? new Progress<CutProgressUpdate>();
                await VideoPreparation.PrepareAsync(input, output, analysis, ffmpegPath, ffprobePath, reporter, cancellation).ConfigureAwait(false);
                if (frameTime is null) return;
                // A new remux must produce exactly the same complete time/keyframe lists.
                var index = Path.Combine(Path.GetDirectoryName(output)!, "verify.ffindex");
                await new CutToolRunner().RunAsync(frameTime.IndexerPath, ["-c", "-k", output, index], reporter, cancellation).ConfigureAwait(false);
                if (!File.Exists(index) || new FileInfo(index).Length == 0 ||
                    (await CutOutputIdentityVerifier.ReadAsync(index + "_track00.tc.txt", cancellation).ConfigureAwait(false)).Sha256 != frameTime.TimecodeHash ||
                    (await CutOutputIdentityVerifier.ReadAsync(index + "_track00.kf.txt", cancellation).ConfigureAwait(false)).Sha256 != frameTime.KeyframeHash)
                    throw new InvalidDataException("Die erneut vorbereitete MP4 hat andere Bild- oder Keyframe-Zeiten. Kein MP4Box-Schnitt gestartet.");
                reporter.Report(new(CutProgressKind.Output, "Bild- und Keyframe-Zeitlisten der neu vorbereiteten MP4 stimmen exakt mit dem bestätigten Versuch überein."));
            });
    }

    private sealed class ConfirmedMp4BoxFallback(
        Func<IProgress<CutProgressUpdate>?, CancellationToken, Task<ICutEngine>> create) : ICutEngine
    {
        public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
            CancellationToken cancellationToken = default) =>
            _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

        public Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
            CancellationToken cancellationToken = default) =>
            OtrCanMp4BoxFallbackCutService.RunMp4BoxAsync(create, request, progress, cancellationToken);
    }

    internal static bool RequiresPreparation(CutEngineKind kind, Core.Media.MediaAnalysisResult analysis) =>
        kind == CutEngineKind.Mp4Box && !VideoPreparation.IsMp4(analysis) ||
        (kind is CutEngineKind.OtrCan or CutEngineKind.OtrCanLight) &&
        analysis.FormatName?.Split(',').Any(x => x.Trim().Equals("avi", StringComparison.OrdinalIgnoreCase)) == true &&
        analysis.VideoStreams.Count == 1 && analysis.VideoStreams[0].Index == 0 &&
        analysis.VideoStreams[0].CodecName == "h264";

    private static (OtrCanSettings Settings, FfmpegSettings Ffmpeg, OtrCanToolPaths Paths) ResolveNative(
        OtrCanSettings native, FfmpegSettings? ffmpegSettings = null)
    {
        native = AudioDevelopmentEngine.Resolve(native, AppContext.BaseDirectory);
        var ffmpeg = ffmpegSettings ?? new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
        var resolver = new ToolPathResolver();
        var paths = new OtrCanToolPaths(native.ExecutablePath, native.FfmsIndexExecutablePath,
            resolver.Resolve(BundledToolKind.Ffmpeg, ffmpeg.FfmpegExecutablePath),
            resolver.Resolve(BundledToolKind.Ffprobe, ffmpeg.FfprobeExecutablePath));
        return (native, ffmpeg, paths);
    }

    private static ICutEngine CreateOtrCan(OtrCanSettings settings,
        Func<AacEmergencyOffer, CancellationToken, Task<AacEmergencyChoice?>>? confirm, FfmpegSettings? ffmpegSettings = null)
    {
        var (native, ffmpeg, paths) = ResolveNative(settings, ffmpegSettings);
        var normal = CreateCheckedOtrCan(native, ffmpeg, paths);
        return confirm is null ? normal : new OtrCanAacEmergencyCutService(normal,
            selected => CreateCheckedOtrCan(native, ffmpeg, paths, legacyIndex: selected),
            new AacEmergencySource(paths), confirm);
    }

    private static OtrCanCutService CreateCheckedOtrCan(OtrCanSettings native, FfmpegSettings ffmpeg, OtrCanToolPaths paths,
        int? legacyIndex = null, IReadOnlyList<int>? verifiedIndices = null, bool copyAudioPackets = false) =>
        new(paths, checkTools: async (requireMp3, token) =>
        {
            var results = await new OtrCanToolChecker().CheckAsync(native, ffmpeg, token, requireMp3,
                requireLight: copyAudioPackets).ConfigureAwait(false);
            if (results.Any(r => !r.IsAvailable))
                throw new InvalidOperationException(string.Join(Environment.NewLine,
                    results.Where(r => !r.IsAvailable).Select(r => $"{r.Name}: {r.Message}")));
            await new ToolFunctionChecks().EnsureNoKnownFailureAsync(ToolFunction.FfmpegStreamcopy,
                [paths.Ffmpeg, paths.Ffprobe], token).ConfigureAwait(false);
        }, retainedAudioStreamIndex: legacyIndex, verifiedAudioStreamIndices: verifiedIndices,
            copyAudioPackets: copyAudioPackets,
            frameTimePacketCounter: legacyIndex is null && verifiedIndices is null ? new FfprobePacketCounter(paths.Ffprobe).RunAsync : null);
}

using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Cutting;
using CutAssistantNext.Media.Tools;
using System.IO;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed class ConfiguredMp4BoxCutServiceFactory
{
    private readonly Func<CutApplicationSettings?> _settingsProvider;

    private readonly Func<
        string,
        IProgress<CutProgressUpdate>?,
        IMp4BoxRunner> _runnerFactory;

    private readonly ToolPathResolver _toolPathResolver;

    internal ConfiguredMp4BoxCutServiceFactory(
        Func<CutApplicationSettings?> settingsProvider,
        Func<string, IMp4BoxRunner> runnerFactory,
        ToolPathResolver? toolPathResolver = null)
        : this(
            settingsProvider,
            (path, _) => runnerFactory(path),
            toolPathResolver)
    {
        ArgumentNullException.ThrowIfNull(
            runnerFactory);
    }

    internal ConfiguredMp4BoxCutServiceFactory(
        Func<CutApplicationSettings?> settingsProvider,
        Func<
            string,
            IProgress<CutProgressUpdate>?,
            IMp4BoxRunner> runnerFactory,
        ToolPathResolver? toolPathResolver = null)
    {
        ArgumentNullException.ThrowIfNull(
            settingsProvider);

        ArgumentNullException.ThrowIfNull(
            runnerFactory);

        _settingsProvider =
            settingsProvider;

        _runnerFactory =
            runnerFactory;

        _toolPathResolver =
            toolPathResolver ?? new ToolPathResolver();
    }

    public Mp4BoxCutService Create()
    {
        return Create(
            progress: null);
    }

    public Mp4BoxCutService Create(
        IProgress<CutProgressUpdate>? progress, ICutOutputAnalyzer? outputAnalyzer = null,
        Func<CancellationToken, Task>? checkTools = null)
    {
        var settings =
            _settingsProvider()
            ?? CutApplicationSettings.CreateDefault();

        var executablePath =
            _toolPathResolver.Resolve(
                BundledToolKind.Mp4Box,
                settings.ExecutablePath);

        var runner =
            _runnerFactory(
                executablePath,
                progress);

        return new Mp4BoxCutService(
            runner, outputAnalyzer ?? new ConfiguredCutOutputAnalyzer(),
            checkTools ?? (token => new ToolFunctionChecks().EnsureMp4BoxNoKnownFailureAsync(executablePath, token)));
    }

    internal async Task<Mp4BoxCutService> CreateCheckedAsync(IProgress<CutProgressUpdate>? progress,
        CancellationToken token, IToolProbeRunner? probe = null, FfmpegSettings? toolSettings = null,
        bool verifyTargetSnapshot = false, CutOutputIdentity? targetSnapshot = null)
    {
        var path = await ResolveAvailableAsync(token, probe).ConfigureAwait(false);
        progress?.Report(new(CutProgressKind.Output, "MP4Box ist verfügbar; der bestätigte neue Schnitt wird gestartet."));
        return new Mp4BoxCutService(_runnerFactory(path, progress), new ConfiguredCutOutputAnalyzer(toolSettings),
            checkTools: token => new ToolFunctionChecks().EnsureMp4BoxNoKnownFailureAsync(path, token, toolSettings),
            verifyTargetSnapshot: verifyTargetSnapshot, targetSnapshot: targetSnapshot);
    }

    internal async Task<(bool Available, string? Reason)> CheckFrameTimeAvailabilityAsync(FfmpegSettings ffmpeg,
        bool needsPreparation, CancellationToken token)
    {
        try
        {
            var path = await ResolveAvailableAsync(token).ConfigureAwait(false);
            var checker = new FfmpegToolChecker();
            var probe = await checker.CheckOneAsync(BundledToolKind.Ffprobe, ffmpeg.FfprobeExecutablePath, token).ConfigureAwait(false);
            if (!probe.IsAvailable) return (false, probe.Message);
            var checks = new ToolFunctionChecks();
            await checks.EnsureMp4BoxNoKnownFailureAsync(path, token, ffmpeg).ConfigureAwait(false);
            if (needsPreparation)
            {
                var pair = await checker.CheckAsync(ffmpeg, token).ConfigureAwait(false);
                if (!FfmpegToolChecker.IsMatchingPair(pair)) return (false, "FFmpeg und ffprobe müssen aus demselben unterstützten Build stammen.");
                await checks.EnsureNoKnownFailureAsync(ToolFunction.FfmpegStreamcopy, checks.FfmpegPaths(ffmpeg), token).ConfigureAwait(false);
            }
            return (true, null);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception or TimeoutException)
        { return (false, e.Message); }
    }
    internal async Task<(bool Available, string? Reason)> CheckAvailabilityAsync(CancellationToken token)
    {
        try { await ResolveAvailableAsync(token).ConfigureAwait(false); return (true, null); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception or TimeoutException)
        { return (false, e.Message); }
    }

    private async Task<string> ResolveAvailableAsync(CancellationToken token, IToolProbeRunner? probe = null)
    {
        token.ThrowIfCancellationRequested();
        var settings = _settingsProvider() ?? CutApplicationSettings.CreateDefault();
        var path = _toolPathResolver.Resolve(BundledToolKind.Mp4Box, settings.ExecutablePath);
        if (!Path.IsPathFullyQualified(path) || !Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(path))
            throw new FileNotFoundException("MP4Box ist nicht verfügbar. Bitte den MP4Box-Pfad in den Einstellungen prüfen.", path);
        await new ToolFunctionChecks(probe: probe).QueryMp4BoxVersionAsync(path, token).ConfigureAwait(false);
        return path;
    }
}

using System.Globalization;
using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Cutting;
using CutAssistantNext.Media.Tools;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record OtrCanToolPaths(string Engine, string Indexer, string Ffmpeg, string Ffprobe);

/// <summary>CAN owns indexing, work files, validation and final publication.</summary>
internal sealed class OtrCanCutService : ICutEngine
{
    private const string OutputAudioStructureMismatch = "Die Audiostruktur der Ausgabe weicht vom Original ab.";
    private const string LightAbort = " otr-can Light hat den Schnitt abgebrochen. Es wurde keine Ausgabe übernommen.";

    private readonly OtrCanToolPaths _tools;
    private readonly int? _retainedAudioStreamIndex;
    private readonly IReadOnlyList<int>? _verifiedAudioStreamIndices;
    private readonly bool _copyAudioPackets;
    private readonly ICutToolRunner _runner;
    private readonly Func<string, CancellationToken, Task<MediaAnalysisResult>> _analyze;
    private readonly Func<bool, CancellationToken, Task> _checkTools;
    private readonly Func<string, CancellationToken, Task<IReadOnlyDictionary<int, long>>>? _frameTimePacketCounter;

    internal OtrCanCutService(OtrCanToolPaths tools, ICutToolRunner? runner = null,
        Func<string, CancellationToken, Task<MediaAnalysisResult>>? analyze = null,
        Func<bool, CancellationToken, Task>? checkTools = null,
        int? retainedAudioStreamIndex = null, IReadOnlyList<int>? verifiedAudioStreamIndices = null,
        bool copyAudioPackets = false,
        Func<string, CancellationToken, Task<IReadOnlyDictionary<int, long>>>? frameTimePacketCounter = null)
    {
        _tools = tools;
        _copyAudioPackets = copyAudioPackets;
        if (copyAudioPackets && retainedAudioStreamIndex is not null)
            throw new ArgumentException("otr-can Light benötigt eine nachgewiesene Spur-Abwahl.");
        _retainedAudioStreamIndex = retainedAudioStreamIndex;
        _verifiedAudioStreamIndices = verifiedAudioStreamIndices?.ToArray();
        _runner = runner ?? new CutToolRunner();
        _analyze = analyze ?? new FfprobeRunner(tools.Ffprobe).RunAsync;
        _checkTools = checkTools ?? ((_, _) => Task.CompletedTask);
        _frameTimePacketCounter = frameTimePacketCounter;
    }

    public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => RunCoreAsync(request, progress, cancellationToken), cancellationToken);

    public async Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        await RunAsync(request, progress, cancellationToken).ConfigureAwait(false);
        return CutResult.Planned(request.OutputFilePath, request.KeepSegments, _copyAudioPackets
            ? "otr-can Light: Tonpakete unverändert übernommen. Kurze hörbare Übergänge sind möglich."
            : null);
    }

    private async Task RunCoreAsync(CutRequest request, IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(request);
        token.ThrowIfCancellationRequested();
        foreach (var tool in new[] { _tools.Engine, _tools.Indexer, _tools.Ffmpeg, _tools.Ffprobe })
        {
            if (!Path.IsPathFullyQualified(tool) || !File.Exists(tool))
                throw new FileNotFoundException("Bitte die OTR-CAN- und FFmpeg-Werkzeugpfade prüfen.", tool);
        }
        if (!File.Exists(request.OriginalFilePath)) throw new FileNotFoundException("Die Originaldatei fehlt.", request.OriginalFilePath);
        using var originalLock = _frameTimePacketCounter is null ? null :
            new FileStream(request.OriginalFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (!Path.GetExtension(request.OutputFilePath).Equals(".mp4", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("OTR-CAN erzeugt in CAN eine MP4-Ausgabe.");
        var parent = Path.GetDirectoryName(request.OutputFilePath)!;
        if (!Directory.Exists(parent)) throw new DirectoryNotFoundException("Der Ausgabeordner fehlt.");
        var existed = File.Exists(request.OutputFilePath);
        if (existed && !request.OverwriteExistingOutput) throw new IOException("Die Ausgabedatei existiert bereits.");
        var expectedTarget = existed
            ? await CutOutputIdentityVerifier.ReadAsync(request.OutputFilePath, token).ConfigureAwait(false) : null;
        if (!File.Exists(request.SourceFilePath)) throw new FileNotFoundException("Die Schnittquelle fehlt.", request.SourceFilePath);
        Report(CutProgressKind.Status, "OTR-CAN-Werkzeuge werden geprüft …");
        var original = await _analyze(request.OriginalFilePath, token).ConfigureAwait(false);
        var expectedOriginal = _verifiedAudioStreamIndices is null
            ? ExpectedOriginal(original, _retainedAudioStreamIndex)
            : ExpectedVerifiedTracks(original, _verifiedAudioStreamIndices);
        await _checkTools(!_copyAudioPackets && original.AudioStreams.Any(s => s.CodecName == "mp3"), token)
            .ConfigureAwait(false);
        var source = string.Equals(request.SourceFilePath, request.OriginalFilePath, StringComparison.OrdinalIgnoreCase)
            ? original : await _analyze(request.SourceFilePath, token).ConfigureAwait(false);
        if (_retainedAudioStreamIndex is not null || _verifiedAudioStreamIndices is not null ||
            !string.Equals(request.SourceFilePath, request.OriginalFilePath, StringComparison.OrdinalIgnoreCase))
            ValidateOutput(expectedOriginal, source, allowMp3Conversion: false);
        if (source.VideoStreams.Count != 1 || source.VideoStreams[0].Index != 0)
            throw new InvalidOperationException("OTR-CAN unterstützt derzeit genau eine Videospur an Streamposition 0.");
        if (source.Duration is { } duration && request.KeepSegments[^1].End > duration + TimeSpan.FromMilliseconds(100))
            throw new ArgumentException("Die Behaltebereiche reichen über die Videolaufzeit hinaus.");
        var cutlist = BuildCutlist(request);
        using var workspace = CutWorkspace.Create(request.OutputFilePath, request.WorkingDirectory, progress);
        var sourceBytes = new FileInfo(request.SourceFilePath).Length;
        var estimate = _copyAudioPackets
            ? CutStorageEstimate.OtrCanLight(sourceBytes)
            : CutStorageEstimate.OtrCan(sourceBytes,
                TimeSpan.FromTicks(request.KeepSegments.Sum(segment => segment.Duration.Ticks)),
                source.AudioStreams.Sum(track => (long)(track.SampleRate ?? 48000) * (track.Channels ?? 2) * 8),
                source.Duration);
        CutStoragePreflight.EnsureSufficient(request.SourceFilePath, workspace.DirectoryPath, request.OutputFilePath, estimate, progress);
        var work = Path.Combine(workspace.DirectoryPath, "engine");
        var pending = Path.Combine(workspace.DirectoryPath, "output.mp4");
        Directory.CreateDirectory(work);
        Report(CutProgressKind.Output, "otr-can-Arbeitsverzeichnis: " + work);
        try
        {
            var index = Path.Combine(work, "source.ffindex");
            Report(CutProgressKind.Status, "FFMS2 indexiert die Schnittquelle einmal …");
            await _runner.RunAsync(_tools.Indexer, ["-c", "-k", request.SourceFilePath, index],
                new OtrCanProgressReporter(progress, request.KeepSegments.Count, indexing: true), token).ConfigureAwait(false);
            foreach (var path in new[] { index, index + "_track00.tc.txt", index + "_track00.kf.txt" })
                if (!File.Exists(path) || new FileInfo(path).Length == 0)
                    throw new InvalidOperationException("FFMS2 hat keinen vollständigen Videoindex erzeugt.");
            Report(CutProgressKind.Status, "Bildzeiten werden vor dem OTR-CAN-Aufruf geprüft …");
            TimeSpan frameInterval;
            try
            {
                using var timecodes = File.OpenText(index + "_track00.tc.txt");
                var grid = await FfmsTimecodeValidator.ValidateOtrCanGridAsync(timecodes, token).ConfigureAwait(false);
                frameInterval = grid.FrameInterval;
                Report(CutProgressKind.Output, $"Bildzeiten geprüft: {grid.FrameCount:N0} Frames, eindeutig und aufsteigend; {frameInterval.TotalMilliseconds:0}-ms-Zeitstruktur bestätigt.");
            }
            catch (InvalidDataException error)
            {
                Report(CutProgressKind.Output, "Zeitstempelprüfung: " + error.Message);
                if (error.InnerException is FfmsAmbiguousTimecodeException ambiguity && _frameTimePacketCounter is not null &&
                    _retainedAudioStreamIndex is null && _verifiedAudioStreamIndices is null &&
                    VideoPreparation.IsMp4(source) && request.FramesPerSecond is { } fps && source.Duration is { } sourceDuration)
                {
                    // This is a separate, non-mutating qualification. The strict validator has already rejected the motor.
                    FrameTimeFallbackEvidence? evidence = null;
                    try
                    {
                        var counts = await _frameTimePacketCounter(request.SourceFilePath, token).ConfigureAwait(false);
                        if (counts.Count != 1 || !counts.TryGetValue(0, out var count))
                            throw new InvalidDataException("Videopaketanzahl nicht eindeutig.");
                        if (!StringComparer.OrdinalIgnoreCase.Equals(request.SourceFilePath, request.OriginalFilePath))
                        {
                            if (!ConfiguredCutEngineFactory.RequiresPreparation(CutEngineKind.OtrCanLight, original))
                                throw new InvalidDataException("Nicht nachgewiesene Arbeitsquelle.");
                            var originalCounts = await _frameTimePacketCounter(request.OriginalFilePath, token).ConfigureAwait(false);
                            VideoPreparation.Validate(original, source, originalVideoPacketCounts: originalCounts,
                                preparedVideoPacketCounts: counts);
                        }
                        using var times = File.OpenText(index + "_track00.tc.txt");
                        using var keys = File.OpenText(index + "_track00.kf.txt");
                        await FfmsKeyframeFallbackAssessment.AssessAsync(times, keys, count, fps, sourceDuration, request.KeepSegments, token).ConfigureAwait(false);
                        var identity = await CutOutputIdentityVerifier.ReadAsync(request.OriginalFilePath, token).ConfigureAwait(false);
                        var timecodeHash = (await CutOutputIdentityVerifier.ReadAsync(index + "_track00.tc.txt", token).ConfigureAwait(false)).Sha256;
                        var keyframeHash = (await CutOutputIdentityVerifier.ReadAsync(index + "_track00.kf.txt", token).ConfigureAwait(false)).Sha256;
                        evidence = new(request.WithSourceFilePath(request.OriginalFilePath), identity, expectedTarget,
                            !VideoPreparation.IsMp4(original), _tools.Indexer, timecodeHash, keyframeHash);
                        Report(CutProgressKind.Output, $"Zeitbasierte MP4Box-Alternative geprüft: Bild {ambiguity.Frame}, " +
                            $"{ambiguity.PreviousMicroseconds} → {ambiguity.CurrentMicroseconds} µs; vollständiger Index und Behaltebereiche geprüft.");
                    }
                    catch (Exception assessmentError) when (assessmentError is IOException or InvalidDataException or InvalidOperationException or ArgumentException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or TimeoutException)
                    {
                        Report(CutProgressKind.Output, "MP4Box-Alternative nicht nachgewiesen: " + assessmentError.Message);
                    }
                    if (evidence is not null)
                    {
                        workspace.Dispose();
                        if (Directory.Exists(workspace.DirectoryPath))
                            throw new IOException("Der bisherige Schnittarbeitsbereich konnte nicht bereinigt werden. Kein MP4Box-Neustart.", error);
                        throw new OtrCanFrameTimeFailureException(_copyAudioPackets, error, evidence);
                    }
                }
                throw new InvalidOperationException(
                    "OTR-CAN wurde nicht gestartet: Für diese Datei liegen keine verlässlich aufsteigenden Bildzeiten vor. " +
                    "Bitte verwende gegebenenfalls MP4Box und prüfe anschließend Bild, Ton und Schnittübergänge.", error);
            }
            catch (NotSupportedException error)
            {
                Report(CutProgressKind.Output, "Zeitstrukturprüfung: " + error.Message);
                throw new InvalidOperationException(
                    "OTR-CAN wurde nicht gestartet: Diese Aufnahme hat keine vom Motor unterstützte Zeitstruktur. " +
                    "Er benötigt konstante 25 oder 50 Bilder pro Sekunde ab Zeit null. " +
                    "Bitte verwende gegebenenfalls MP4Box und prüfe anschließend Bild, Ton und Schnittübergänge.", error);
            }
            token.ThrowIfCancellationRequested();
            Report(CutProgressKind.Status, _copyAudioPackets
                ? "otr-can Light schneidet das Bild framegenau und kopiert den Ton …"
                : "OTR-CAN schneidet mit CPU-Encoding …");
            if (_copyAudioPackets)
                Report(CutProgressKind.Output, "Schnittverfahren: otr-can Light · unveränderte Audio-Paketnutzdaten. Kurze hörbare Übergänge sind möglich.");
            Report(CutProgressKind.Output, "Verwendeter otr-can-Motor: " + _tools.Engine);
            try
            {
                List<string> arguments = ["-vv", "cut-can", "--input", request.SourceFilePath, "--output", pending,
                    "--index", index, "--temp-dir", work, "--cutlist", cutlist,
                    "--ffmpeg", _tools.Ffmpeg, "--ffprobe", _tools.Ffprobe];
                if (_copyAudioPackets)
                    arguments.Add("--copy-audio-packets");
                else if (request.AllowEac3Reencode)
                    arguments.Add("--allow-eac3-reencode");
                await _runner.RunAsync(_tools.Engine, arguments,
                    new OtrCanProgressReporter(progress, request.KeepSegments.Count, indexing: false), token).ConfigureAwait(false);
            }
            catch (InvalidOperationException error) when (
                _copyAudioPackets && DescribeLightAudioFailure(error.Message) is { } diagnosis)
            {
                throw new OtrCanAudioFailureException(original, source, error, lightDiagnosis: diagnosis,
                    verifiedLightFrameInterval: frameInterval);
            }
            catch (InvalidOperationException error) when (
                !_copyAudioPackets && OtrCanAudioFailureException.IsAudioFailure(error.Message))
            {
                var diagnostic = OtrCanAudioDiagnostic.Read(work, source, request);
                var failure = new OtrCanAudioFailureException(original, source, error, diagnostic,
                    allowAacEmergency: _retainedAudioStreamIndex is null && _verifiedAudioStreamIndices is null);
                throw failure;
            }
            if (!File.Exists(pending) || new FileInfo(pending).Length == 0)
                throw new InvalidOperationException("OTR-CAN hat keine Ausgabedatei erzeugt.");
            Report(CutProgressKind.Status, "MP4-Ausgabe und Tonspuren werden geprüft …");
            var output = await _analyze(pending, token).ConfigureAwait(false);
            try
            {
                ValidateOutput(expectedOriginal, output, allowMp3Conversion: !_copyAudioPackets);
            }
            catch (InvalidOperationException error) when (_copyAudioPackets && error.Message == OutputAudioStructureMismatch)
            {
                throw new OtrCanAudioFailureException(original, source, error,
                    lightDiagnosis: OutputAudioStructureMismatch + LightAbort, verifiedLightFrameInterval: frameInterval);
            }
            token.ThrowIfCancellationRequested();
            await CutOutputPublisher.PublishAsync(pending, request.OutputFilePath,
                existed && request.OverwriteExistingOutput, progress, token, expectedTarget).ConfigureAwait(false);
            Report(CutProgressKind.Status, _copyAudioPackets ? "otr-can Light abgeschlossen." : "OTR-CAN-Schnitt abgeschlossen.");
            Report(CutProgressKind.Output, "Bitte alle Schnittübergänge und die Tonsynchronität jeder Tonspur kontrollieren.");
        }
        catch (Exception error) when (error is not OperationCanceledException and not OutOfMemoryException)
        {
            CutStoragePreflight.ReportFailure(error, workspace.DirectoryPath, request.OutputFilePath, progress);
            throw;
        }

        void Report(CutProgressKind kind, string message) => progress?.Report(new(kind, message));
    }

    internal static string? DescribeLightAudioFailure(string message)
    {
        // The native motor attaches this context only to verification of a copied audio track.
        if (!message.Contains("otr-can Light audio track ", StringComparison.Ordinal))
            return null;

        if (message.Contains("Audio channels changed during mux", StringComparison.Ordinal) ||
            message.Contains("Audio channel_layout changed during mux", StringComparison.Ordinal))
            return "Die Kanalzahl oder Kanalbelegung einer Tonspur stimmt in der MP4-Ausgabe nicht mit der Quelle überein." + LightAbort;

        return "Eine kopierte Tonspur hat die Prüfung der Tonpakete, Zeitstempel oder Spureigenschaften nicht bestanden." + LightAbort;
    }

    internal static MediaAnalysisResult ExpectedOriginal(MediaAnalysisResult original, int? selected)
    {
        if (selected is null) return original;
        var track = original.AudioStreams.SingleOrDefault(s => s.Index == selected);
        if (original.AudioStreams.Count < 2 || track?.CodecName != "aac")
            throw new ArgumentException("Die freigegebene AAC-Tonspur ist nicht vorhanden.");
        return original with { AudioStreams = [track] };
    }

    internal static MediaAnalysisResult ExpectedVerifiedTracks(MediaAnalysisResult original, IReadOnlyList<int> retained)
    {
        var tracks = original.AudioStreams.Where(track => retained.Contains(track.Index)).ToArray();
        if (tracks.Length == 0 || tracks.Length >= original.AudioStreams.Count ||
            !tracks.Select(track => track.Index).SequenceEqual(retained) ||
            tracks.Any(track => track.CodecName is not ("aac" or "ac3")))
            throw new ArgumentException("Die bestätigten Resttonspuren sind nicht verfügbar.");
        return original with { AudioStreams = tracks };
    }

    internal static string BuildCutlist(CutRequest request)
    {
        // The native time syntax is limited to less than 24 hours. Keep duration unchanged.
        if (request.KeepSegments.Any(s => s.End >= TimeSpan.FromDays(1)))
            throw new ArgumentException("OTR-CAN unterstützt derzeit Schnittzeiten unter 24 Stunden.");
        return "times:" + string.Concat(request.KeepSegments.Select(s =>
            $"[{Format(s.Start)},{Format(s.End)}]"));
        static string Format(TimeSpan time) => time.ToString(@"hh\:mm\:ss\.fffffff", CultureInfo.InvariantCulture);
    }

    internal static void ValidateOutput(MediaAnalysisResult original, MediaAnalysisResult output, bool allowMp3Conversion = true)
    {
        if (!VideoPreparation.IsMp4(output) || output.Duration is not { } duration || duration <= TimeSpan.Zero ||
            output.VideoStreams.Count != original.VideoStreams.Count || output.AudioStreams.Count != original.AudioStreams.Count)
            throw new InvalidOperationException("Die MP4-Ausgabe ist unvollständig oder ihre Ton-/Videospuren fehlen.");
        foreach (var pair in original.VideoStreams.Zip(output.VideoStreams))
            if (pair.First.CodecName != pair.Second.CodecName || pair.First.Width != pair.Second.Width || pair.First.Height != pair.Second.Height)
                throw new InvalidOperationException("Videocodec oder Auflösung der Ausgabe weichen vom Original ab.");
        foreach (var pair in original.AudioStreams.Zip(output.AudioStreams))
            if (pair.Second.CodecName != (allowMp3Conversion && pair.First.CodecName == "mp3" ? "aac" : pair.First.CodecName) ||
                pair.First.SampleRate != pair.Second.SampleRate || pair.First.Channels != pair.Second.Channels ||
                !string.IsNullOrEmpty(pair.First.ChannelLayout) && pair.First.ChannelLayout != pair.Second.ChannelLayout)
                throw new InvalidOperationException(OutputAudioStructureMismatch);
    }
}

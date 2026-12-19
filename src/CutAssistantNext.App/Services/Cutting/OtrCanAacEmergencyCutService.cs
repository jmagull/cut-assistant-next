using System.IO;
using CutAssistantNext.Media.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Tools;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record AacEmergencyChoice(AudioStreamInfo Original, AudioStreamInfo Source)
{
    public string Description => $"Spur {Original.Index}: AAC · {Original.Language ?? "Sprache unbekannt"} · " +
        $"{Original.Channels} Kanäle · {Original.SampleRate} Hz" +
        (string.IsNullOrWhiteSpace(Original.Title) ? "" : $" · {Original.Title}");
}

internal sealed record AacEmergencyOffer(MediaAnalysisResult Original, MediaAnalysisResult Source,
    IReadOnlyList<AacEmergencyChoice> Choices)
{
    internal static AacEmergencyOffer? Create(MediaAnalysisResult original, MediaAnalysisResult source)
    {
        if (original.AudioStreams.Count < 2 || original.AudioStreams.Count != source.AudioStreams.Count) return null;
        var choices = original.AudioStreams.Zip(source.AudioStreams)
            .Where(p => p.First.CodecName == "aac" && p.Second.CodecName == "aac" &&
                p.First.SampleRate == p.Second.SampleRate && p.First.Channels == p.Second.Channels &&
                p.First.ChannelLayout == p.Second.ChannelLayout)
            .Select(p => new AacEmergencyChoice(p.First, p.Second)).ToArray();
        return choices.Length == 0 ? null : new(original, source, Array.AsReadOnly(choices));
    }

    internal string Notice(AacEmergencyChoice choice) =>
        $"Notfallausgabe: nur {choice.Description}. Entfallene Tonspuren: " +
        string.Join(", ", Original.AudioStreams.Where(s => s.Index != choice.Original.Index)
            .Select(s => $"Spur {s.Index} ({s.CodecName}, {s.Language ?? "Sprache unbekannt"}, {s.Channels} Kanäle)")) + ".";
}

internal sealed class OtrCanAudioFailureException(
    MediaAnalysisResult original, MediaAnalysisResult source, Exception inner,
    OtrCanAudioDiagnostic? diagnostic = null, bool allowAacEmergency = true, string? lightDiagnosis = null,
    TimeSpan? verifiedLightFrameInterval = null)
    : InvalidOperationException(lightDiagnosis ?? diagnostic?.Description ?? (HasMarker(inner, "[eac3-reencode-required-v1]") ?
        "Eine Schnittgrenze liegt innerhalb eines E-AC-3-Pakets. Die benötigten Quellpakete liegen ohne Lücke vor. Eine Neukodierung kann die gesetzten Schnittgrenzen erhalten." :
        HasMarker(inner, "[eac3-packet-copy-rejected-v1]") ?
        "Die E-AC-3-Tonspur lässt sich an diesen Schnittgrenzen nicht sicher unverändert übernehmen. " +
        "Die Schnittgrenzen bleiben unverändert. Die technische Ursache steht im Protokoll." :
        "otr-can konnte den Ton nicht sicher verarbeiten. Die strenge Audioverarbeitung wurde abgebrochen. " +
        "Die Ursache ist nicht eindeutig als reparierbare Zeitlücke nachgewiesen. Technische Einzelheiten stehen im Protokoll."), inner)
{
    internal bool IsFromLight { get; } = lightDiagnosis is not null;
    internal TimeSpan? VerifiedLightFrameInterval { get; } = lightDiagnosis is null ? null : verifiedLightFrameInterval;
    internal bool IsUnsupportedEac3 { get; } = lightDiagnosis is null && HasUnsupportedEac3Reason(inner);
    internal bool IsEac3PacketCopyRejected { get; } = lightDiagnosis is null && HasMarker(inner, "[eac3-packet-copy-rejected-v1]");
    internal bool RequiresEac3Reencode { get; } = lightDiagnosis is null && HasMarker(inner, "[eac3-reencode-required-v1]");

    private static bool HasMarker(Exception error, string marker)
    {
        for (Exception? current = error; current is not null; current = current.InnerException)
            if (current.Message.Contains(marker, StringComparison.Ordinal))
                return true;
        return false;
    }

    private static bool HasUnsupportedEac3Reason(Exception error)
    {
        const string reason = "Unsupported audio codec eac3";
        for (Exception? current = error; current is not null; current = current.InnerException)
        {
            foreach (var line in current.Message.Split('\n'))
            {
                var text = line.TrimEnd('\r', ' ', '\t');
                if (text.Equals(reason, StringComparison.Ordinal) ||
                    text.EndsWith(": " + reason, StringComparison.Ordinal))
                    return true;
            }
        }
        return false;
    }

    internal OtrCanAudioDiagnostic? Diagnostic { get; } = diagnostic;
    internal bool CanCopyAudioWithLight { get; } = lightDiagnosis is null && VideoPreparation.IsMp4(source) &&
        source.VideoStreams is [{ Index: 0, CodecName: "h264" }] &&
        source.AudioStreams.Count > 0 && source.AudioStreams.All(track => track.CodecName is "aac" or "ac3" or "eac3" or "mp3");

    internal int SourceAudioTrackCount { get; } = source.AudioStreams.Count;
    internal AacEmergencyOffer? Offer { get; } = lightDiagnosis is null && allowAacEmergency && IsLegacyProcessingFailure(inner.Message)
        ? AacEmergencyOffer.Create(original, source) : null;
    internal static bool IsLegacyProcessingFailure(string message) =>
        message.Contains("PCM assembly emitted warnings; cut rejected", StringComparison.Ordinal) ||
        message.Contains("PCM assembly failed:", StringComparison.Ordinal);
    internal static bool IsAudioFailure(string message) =>
        IsLegacyProcessingFailure(message) ||
        message.Contains("[audio-processing-failure-v1]", StringComparison.Ordinal) ||
        message.Contains("[audio-diagnostic-v1]", StringComparison.Ordinal) ||
        message.Contains("PCM count differs for audio stream ", StringComparison.Ordinal);
}

internal interface IAacEmergencySource
{
    Task<string> PrepareAsync(CutRequest request, AacEmergencyOffer offer, AacEmergencyChoice choice,
        string work, IProgress<CutProgressUpdate>? progress, CancellationToken token);
}

internal sealed class AacEmergencySource : IAacEmergencySource
{
    private readonly SelectedAudioSource _source;

    internal AacEmergencySource(OtrCanToolPaths tools, ICutToolRunner? runner = null,
        Func<string, CancellationToken, Task<MediaAnalysisResult>>? analyze = null,
        Func<string, string, IReadOnlyList<(int, int)>, CancellationToken, Task>? verify = null)
    {
        _source = new SelectedAudioSource(tools.Ffmpeg, tools.Ffprobe, runner, analyze, verify);
    }

    public Task<string> PrepareAsync(CutRequest request, AacEmergencyOffer offer, AacEmergencyChoice choice,
        string work, IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        if (!offer.Choices.Contains(choice)) throw new ArgumentException("Die Tonspur wurde nicht angeboten.");
        return _source.PrepareAsync(request.SourceFilePath, offer.Source, choice.Source, work,
            "aac-source.mp4", progress, token);
    }
}

/// <summary>Retries with one AAC stream only after a specific audio failure and explicit caller consent.</summary>
internal sealed class OtrCanAacEmergencyCutService(
    ICutEngine normal, Func<int, ICutEngine> selectedEngine, IAacEmergencySource preparation,
    Func<AacEmergencyOffer, CancellationToken, Task<AacEmergencyChoice?>> confirm) : ICutEngine
{
    public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default) =>
        _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

    public async Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try { return await normal.RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false); }
        catch (OtrCanAudioFailureException failure) when (failure.Offer is not null)
        {
            var offer = failure.Offer;
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report(new(CutProgressKind.Status, "Tonverarbeitung fehlgeschlagen – AAC-Notfallauswahl …"));
            var choice = await confirm(offer, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (choice is null) throw;
            if (!offer.Choices.Contains(choice)) throw new ArgumentException("Ungültige AAC-Tonspurauswahl.");
            var notice = offer.Notice(choice);
            return await RetryWithPreparedSourceAsync(request, notice, async work =>
            {
                try
                {
                    return await preparation.PrepareAsync(request, offer, choice, work, progress, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception error) when (error is InvalidDataException or InvalidOperationException)
                {
                    progress?.Report(new(CutProgressKind.Output, "Die bestätigte AAC-Alternative konnte nicht sicher vorbereitet werden: " + error.Message));
                    throw new OtrCanAudioFailureException(offer.Original, offer.Source, error, allowAacEmergency: false);
                }
            }, () => selectedEngine(choice.Original.Index), progress, cancellationToken).ConfigureAwait(false);
        }
    }

    internal static async Task<CutResult> RetryWithPreparedSourceAsync(CutRequest request, string notice,
        Func<string, Task<string>> prepare, Func<ICutEngine> createEngine,
        IProgress<CutProgressUpdate>? progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigt: " + notice));
        using var workspace = CutWorkspace.Create(request.OutputFilePath, request.WorkingDirectory, progress);
        CutStoragePreflight.EnsureSufficient(request.SourceFilePath, workspace.DirectoryPath, request.OutputFilePath,
            CutStorageEstimate.Mp4Box(new FileInfo(request.SourceFilePath).Length), progress);
        var parent = workspace.DirectoryPath;
        var name = ".can-aac-" + Guid.NewGuid().ToString("N");
        var work = Path.Combine(parent, name);
        if (Directory.Exists(work) || File.Exists(work)) throw new IOException("Der AAC-Arbeitsbereich existiert bereits.");
        Directory.CreateDirectory(work);
        try
        {
            var prepared = await prepare(work).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            var result = await createEngine().RunWithResultAsync(request.WithSourceFilePath(prepared), progress, token).ConfigureAwait(false);
            return new(result.OutputFilePath, result.Timeline, result.TimingKind,
                notice + (string.IsNullOrWhiteSpace(result.Notice) ? "" : " " + result.Notice));
        }
        finally
        {
            try
            {
                var resolved = Path.GetFullPath(work);
                if (Path.GetDirectoryName(resolved) != parent || Path.GetFileName(resolved) != name ||
                    new DirectoryInfo(resolved).LinkTarget is not null)
                    throw new IOException("Der AAC-Arbeitsbereich hat sich verändert.");
                Directory.Delete(resolved, recursive: true);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                progress?.Report(new(CutProgressKind.Output, $"AAC-Arbeitsbereich konnte nicht gelöscht werden: {error.Message}"));
            }
        }
    }
}

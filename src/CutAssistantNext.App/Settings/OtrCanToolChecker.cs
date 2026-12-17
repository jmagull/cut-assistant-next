using System.IO;
using CutAssistantNext.Media.Tools;

namespace CutAssistantNext.App.Settings;

internal sealed record OtrCanToolCheckResult(string Name, bool IsAvailable, string Message);

internal sealed class OtrCanToolChecker
{
    internal const string Ffms2DownloadUrl = "https://github.com/ffms/ffms2/releases";
    private readonly IToolProbeRunner _probe;
    private readonly ToolPathResolver _resolver;

    internal OtrCanToolChecker(IToolProbeRunner? probe = null, ToolPathResolver? resolver = null)
    {
        _probe = probe ?? new ToolProbeRunner();
        _resolver = resolver ?? new ToolPathResolver();
    }

    internal async Task<IReadOnlyList<OtrCanToolCheckResult>> CheckAsync(
        OtrCanSettings settings, FfmpegSettings ffmpeg, CancellationToken cancellationToken = default, bool requireMp3 = false,
        bool checkEac3 = false, bool requireLight = false)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(ffmpeg);
        var normalized = settings.Normalize();
        var results = new List<OtrCanToolCheckResult>();
        results.Add(await CheckOneAsync("OTR-CAN", normalized.ExecutablePath, ["cut-can", "--help"],
            output => SupportsCanCut(output) && (!requireLight || SupportsLight(output)),
            "CAN-Schnittstelle erkannt.", cancellationToken));
        results.Add(await CheckOneAsync("ffmsindex.exe", normalized.FfmsIndexExecutablePath, [],
            output => output.Contains("ffmsindex", StringComparison.OrdinalIgnoreCase) &&
                output.Contains("-c", StringComparison.Ordinal) && output.Contains("-k", StringComparison.Ordinal),
            "Indexer erreichbar.", cancellationToken));
        var ffmpegResults = await new FfmpegToolChecker(_probe, _resolver).CheckAsync(ffmpeg, cancellationToken);
        results.AddRange(ffmpegResults.Select(result =>
            new OtrCanToolCheckResult(result.Name, result.IsAvailable, result.Message)));
        if (ffmpegResults.All(result => result.IsAvailable) && !FfmpegToolChecker.IsMatchingPair(ffmpegResults))
            results.Add(new("FFmpeg/ffprobe", false, "Die beiden Dateien stammen aus unterschiedlichen Builds. Bitte ein zusammengehöriges Paar auswählen."));
        if (requireMp3 && results[0].IsAvailable)
        {
            var capability = await CheckOneAsync("OTR-CAN MP3", normalized.ExecutablePath, ["capabilities"],
                output => output.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains("mp3-aac-v1"),
                "MP3 wird nach dem Schnitt einmal nach AAC kodiert.", cancellationToken);
            results.Add(capability.IsAvailable ? capability : capability with
            {
                Message = "Dieser Auftrag benötigt otr-can mit MP3-Unterstützung (ab 0.1.5). Bitte unter OTR-CAN-Werkzeuge den passenden Motor auswählen."
            });
        }
        if (checkEac3 && results[0].IsAvailable)
            results.Add(await CheckEac3Async(normalized.ExecutablePath, cancellationToken));
        return results.AsReadOnly();
    }

    internal async Task<(bool Regular, bool Light)> CheckEngineModesAsync(string path, bool requireEac3, CancellationToken cancellationToken)
    {
        var light = false;
        var check = await CheckOneAsync("OTR-CAN", path, ["cut-can", "--help"], output =>
        {
            light = SupportsLight(output);
            return SupportsCanCut(output);
        }, "CAN-Schnittstelle erkannt.", cancellationToken);
        if (!check.IsAvailable) return (false, false);
        var regular = !requireEac3 || (await CheckEac3Async(path, cancellationToken)).IsAvailable;
        return (regular, light);
    }

    private Task<OtrCanToolCheckResult> CheckEac3Async(string path, CancellationToken cancellationToken) =>
        CheckOneAsync("OTR-CAN E-AC-3", path, ["capabilities"],
            output => output.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains("eac3-packet-copy-v1"),
            "E-AC-3 kann bei passenden Paketgrenzen unverändert übernommen werden.", cancellationToken);

    private static bool SupportsCanCut(string output) =>
        new[] { "--input", "--output", "--index", "--temp-dir", "--cutlist", "--ffmpeg", "--ffprobe" }.All(output.Contains);

    private static bool SupportsLight(string output) => output.Contains("--copy-audio-packets", StringComparison.Ordinal);

    internal static void ValidateOptionalPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        if (!Path.IsPathFullyQualified(path) || !string.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Bitte einen vollständigen Pfad zu einer EXE-Datei auswählen oder das Feld leeren.");
        }
    }

    private async Task<OtrCanToolCheckResult> CheckOneAsync(string name, string path, IReadOnlyList<string> arguments,
        Func<string, bool> compatible, string successMessage, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            if (string.IsNullOrWhiteSpace(path)) return new(name, false, "Noch kein Programmpfad eingerichtet.");
            ValidateOptionalPath(path);
            if (!File.Exists(path)) return new(name, false, "Programmdatei nicht gefunden. Bitte Pfad und Installation prüfen.");
            var result = await _probe.RunAsync(path, arguments, cancellationToken).ConfigureAwait(false);
            if (result.ExitCode != 0)
            {
                return new(name, false, "Programmstart oder Prüfung fehlgeschlagen. Bitte das vollständige Werkzeugpaket einschließlich seiner DLLs prüfen.");
            }
            if (!compatible(result.StandardOutput + "\n" + result.StandardError))
            {
                return new(name, false, "Die ausgewählte Programmdatei unterstützt die benötigte Schnittstelle nicht.");
            }
            return new(name, true, successMessage);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or
            InvalidOperationException or System.ComponentModel.Win32Exception or TimeoutException)
        {
            return new(name, false, error.Message);
        }
    }
}

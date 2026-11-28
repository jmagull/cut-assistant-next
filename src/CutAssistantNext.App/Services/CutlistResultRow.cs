using System.Globalization;
using System.IO;
using CutAssistantNext.Cutlists.Compatibility;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed class CutlistResultRow
{
    internal CutlistSearchResult? Server { get; private init; }
    internal string? ServerUrl { get; private init; }
    internal LocalCutlistCandidate? Local { get; private init; }
    internal CutlistDocument? Document { get; private init; }
    internal bool IsAlternativeQuality { get; private init; }
    public string Source => Local is null ? "Server" : "Lokal";
    public int SourceOrder => Local is null ? 0 : 1;
    public long ServerOrder => long.TryParse(Server?.Id, out var id) ? id : long.MinValue;
    public string CutlistFileName { get; private init; } = string.Empty;
    public string DisplayFormat => new CutlistSearchResult { CutlistFileName = CutlistFileName }.DisplayFormat;
    public string Author => Server?.Author ?? Document?.Info.Author ?? "–";
    public string Rating => Server?.Rating ?? "–";
    public string RatingCount => Server?.RatingCount ?? "–";
    public string RatingByAuthor => Server?.RatingByAuthor ?? Document?.Info.RatingByAuthor.ToString(CultureInfo.CurrentCulture) ?? "–";
    public string Cuts => Server?.Cuts ?? Document?.Cuts.Count.ToString(CultureInfo.CurrentCulture) ?? "–";
    public string Duration
    {
        get
        {
            if (Server is not null)
            {
                if (!decimal.TryParse(Server.Duration, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ||
                    seconds < 0 || seconds > TimeSpan.MaxValue.Ticks / (decimal)TimeSpan.TicksPerSecond)
                    return "–";
                return FormatDuration(seconds * 1000);
            }

            return Document is null ? "–" : FormatDuration(
                Document.Cuts.Sum(cut => cut.Duration.Ticks) / (decimal)TimeSpan.TicksPerMillisecond);
        }
    }

    private static string FormatDuration(decimal milliseconds)
    {
        // Round only the display: persisted cut times and the imported document remain untouched.
        var totalMilliseconds = (long)decimal.Round(milliseconds, 0, MidpointRounding.AwayFromZero);
        var hours = totalMilliseconds / 3_600_000;
        var minutes = totalMilliseconds / 60_000 % 60;
        var seconds = totalMilliseconds / 1000 % 60;
        return FormattableString.Invariant($"{hours:00}:{minutes:00}:{seconds:00}.{totalMilliseconds % 1000:000}");
    }
    public string DownloadCount => Server?.DownloadCount ?? "–";
    public string SuggestedMovieName => Server?.SuggestedMovieName ?? Document?.Info.SuggestedMovieName ?? string.Empty;
    public string UserComment => Server?.UserComment ?? Document?.Info.UserComment ?? string.Empty;
    public string Finding { get; private init; } = "Noch nicht geprüft";
    public string Details => Local is null
        ? (IsAlternativeQuality ? _reason + " " : "") + "Server · Prüfung der Cutlist nach dem Herunterladen. " + Server?.Errors
        : string.Join(Environment.NewLine, Local.Paths) + Environment.NewLine + _reason;
    private string _reason = string.Empty;
    public bool CanLoad { get; private init; } = true;

    internal static CutlistResultRow FromServer(CutlistSearchResult result, string serverUrl, string? quality = null) => new()
    {
        Server = result,
        ServerUrl = serverUrl,
        CutlistFileName = result.CutlistFileName,
        IsAlternativeQuality = quality is not null,
        Finding = quality is null ? "Aufnahme zugeordnet" : $"Alternative: {quality}",
        _reason = quality is null ? "" :
            "Andere Aufnahmequalität. Eine andere Dateigröße ist erwartbar; Bildrate, Zeitbasis und Schnittgrenzen können abweichen."
    };

    internal static CutlistResultRow FromLocal(LocalCutlistCandidate candidate, CutlistMediaContext context)
    {
        CutlistDocument? document = null;
        try
        {
            document = candidate.ReadDocument();
            var duration = context.Analysis.Duration ?? throw new InvalidDataException("Mediendauer fehlt.");
            var review = CutlistImportReview.Analyze(document, duration, context.Analysis);
            var reasons = new List<string>();
            var applicable = true;
            var original = Path.GetFileName(context.FilePath);
            var match = CutlistRecordingIdentity.Compare(original, document.General.ApplyToFile);
            if (match == CutlistRecordingMatch.Unclear) reasons.Add("Die Herkunft der Cutlist ist ungeklärt.");
            else if (match != CutlistRecordingMatch.Exact)
            { reasons.Add("ApplyToFile nennt einen anderen Originaldateinamen."); applicable = false; }
            var expected = document.General.OriginalFileSizeBytes;
            var actual = context.Analysis.FileSizeBytes;
            if (expected is null or <= 0 || actual is null or <= 0) reasons.Add("Originaldateigröße nicht bekannt.");
            else if (expected != actual)
                reasons.Add(CutlistFileSizeCompatibilityDetector.FindMismatch(expected, actual) is null
                    ? "Dateigröße weicht innerhalb der bisherigen 5-%-Toleranz ab."
                    : "Dateigröße weicht um mehr als 5 % ab; vorhandene Rückfrage beim Laden beachten.");
            if (review.FrameRateNotice is { } frameRateNotice) reasons.Add(frameRateNotice);
            if (review.FrameRateMismatch) applicable = false;
            if (review.Fragment is not null) reasons.Add("Kurzer Endbereich: CAN prüft die Bildgrenzen beim Laden.");
            if (document.Cuts.Count == 0) reasons.Add("Die geplante Ausgabe ist leer (gesamten Film entfernen).");
            return new CutlistResultRow
            {
                Local = candidate,
                Document = document,
                CutlistFileName = Path.GetFileName(candidate.Paths[0]),
                Finding = !applicable ? "Widerspruch" : reasons.Count == 0 ? "Plausibel passend" : "Unklar",
                CanLoad = applicable,
                _reason = (reasons.Count == 0 ? "Originalname, Dateigröße und Framerate stimmen überein." : string.Join(" ", reasons)) +
                    " Bearbeitungsstand nicht hinterlegt. Dauer = Summe der Behaltebereiche."
            };
        }
        catch (Exception error) when (error is ArgumentException or IOException or InvalidDataException or FormatException or OverflowException)
        {
            var durationMismatch = document is not null && error is InvalidDataException;
            return new CutlistResultRow
            {
                Local = candidate,
                Document = durationMismatch ? document : null,
                CutlistFileName = Path.GetFileName(candidate.Paths[0]),
                Finding = durationMismatch ? "Widerspruch" : "Nicht verarbeitbar",
                CanLoad = false,
                _reason = error.Message
            };
        }
    }
}

using System.Globalization;
using System.IO;
using CutAssistantNext.Cutlists.Compatibility;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed class CutlistResultRow
{
    private const string AlternativeQualityNotice =
        "Andere Aufnahmequalität. Eine andere Dateigröße ist erwartbar; Bildrate, Zeitbasis und Schnittgrenzen können abweichen.";

    internal CutlistSearchResult? Server { get; private init; }
    internal string? ServerUrl { get; private init; }
    internal LocalCutlistCandidate? Local { get; private init; }
    internal CutlistDocument? Document { get; private init; }
    internal CutlistRecordingMatch RecordingMatch { get; private init; } = CutlistRecordingMatch.Exact;
    internal bool IsAlternative => CutlistRecordingIdentity.IsAlternative(RecordingMatch);
    internal bool IsAlternativeQuality => CutlistRecordingIdentity.ChangesQuality(RecordingMatch);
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
        ? (IsAlternative ? _reason + " " : "") + "Server · Prüfung der Cutlist nach dem Herunterladen. " + Server?.Errors
        : string.Join(Environment.NewLine, Local.Paths) + Environment.NewLine + _reason;
    private string _reason = string.Empty;
    public bool CanLoad { get; private init; } = true;

    internal static CutlistResultRow FromServer(CutlistSearchResult result, string serverUrl,
        CutlistRecordingMatch match = CutlistRecordingMatch.Exact, string? quality = null) => new()
    {
        Server = result,
        ServerUrl = serverUrl,
        CutlistFileName = result.CutlistFileName,
        RecordingMatch = match,
        Finding = CutlistRecordingIdentity.IsAlternative(match)
            ? AlternativeFinding(match, quality, result.DisplayFormat) : "Aufnahme zugeordnet",
        _reason = AlternativeNotice(match)
    };

    private static string AlternativeFinding(CutlistRecordingMatch match, string? quality, string format) =>
        CutlistRecordingIdentity.IsIndividualizedAlternative(match) ? $"Vorlage: {format}" :
        match == CutlistRecordingMatch.AlternativeQuality ? $"Alternative: {quality}" : $"Alternative: {format}";

    private static string AlternativeNotice(CutlistRecordingMatch match) => match switch
    {
        CutlistRecordingMatch.AlternativeQuality => AlternativeQualityNotice,
        CutlistRecordingMatch.AlternativeContainer =>
            "Anderer Container bei gleicher Aufnahmequalität. Dateigröße, Zeitbasis und Schnittgrenzen können abweichen.",
        CutlistRecordingMatch.AlternativeQualityAndContainer =>
            "Anderer Container und andere Aufnahmequalität. Dateigröße, Bildrate, Zeitbasis und Schnittgrenzen können abweichen.",
        CutlistRecordingMatch.IndividualizedAlternative =>
            "Andere Aufnahme derselben Ausstrahlung. Nur als Vorlage; Zeitachse und Schnittgrenzen können abweichen. Bitte manuell prüfen.",
        CutlistRecordingMatch.IndividualizedAlternativeQuality =>
            "Andere Aufnahmequalität derselben Ausstrahlung. Nur als Vorlage; Bildrate, Zeitachse und Schnittgrenzen können abweichen. Bitte manuell prüfen.",
        _ => ""
    };

    internal static CutlistResultRow FromLocal(LocalCutlistCandidate candidate, CutlistMediaContext context,
        bool includeOtherQualities = false)
    {
        var fileName = Path.GetFileName(candidate.Paths[0]);
        var offered = CutlistRecordingIdentity.CutlistSourceName(fileName);
        var offeredMatch = CutlistRecordingIdentity.CompareSearchCandidate(context.FilePath, offered);
        CutlistDocument? document = null;
        try
        {
            document = candidate.ReadDocument();
            var duration = context.Analysis.Duration ?? throw new InvalidDataException("Mediendauer fehlt.");
            var reasons = new List<string>();
            var applicable = true;
            var match = CutlistRecordingIdentity.CompareSearchCandidate(context.FilePath, document.General.ApplyToFile, out var quality);
            var sourceMatches = CutlistRecordingIdentity.CompareOfferedSource(context.FilePath, offered,
                document.General.ApplyToFile) == CutlistRecordingMatch.Exact;
            var isAlternative = CutlistRecordingIdentity.IsAlternative(offeredMatch) && match == offeredMatch &&
                CutlistRecordingIdentity.CanOffer(match, includeOtherQualities) && sourceMatches;
            if (isAlternative)
                reasons.Add(AlternativeNotice(match));
            else if ((CutlistRecordingIdentity.IndividualizedSearchText(context.FilePath) is not null &&
                      (!sourceMatches || match != offeredMatch || match != CutlistRecordingMatch.Exact)) ||
                CutlistRecordingIdentity.IsAlternative(offeredMatch) ||
                match == CutlistRecordingMatch.Different || CutlistRecordingIdentity.IsAlternative(match))
            {
                reasons.Add("ApplyToFile nennt einen anderen Originaldateinamen.");
                applicable = false;
            }
            else if (match == CutlistRecordingMatch.Unclear)
                reasons.Add("Die Herkunft der Cutlist ist ungeklärt.");
            var expected = document.General.OriginalFileSizeBytes;
            var actual = context.Analysis.FileSizeBytes;
            if (expected is null or <= 0 || actual is null or <= 0) reasons.Add("Originaldateigröße nicht bekannt.");
            else if (expected != actual)
                reasons.Add(CutlistFileSizeCompatibilityDetector.FindMismatch(expected, actual) is null
                    ? "Dateigröße weicht innerhalb der bisherigen 5-%-Toleranz ab."
                    : "Dateigröße weicht um mehr als 5 % ab; Hinweis beim Laden beachten.");
            if (isAlternative && CutlistFrameRateConversion.CanConvert(document, context.Analysis, match))
                reasons.Add("Abweichende Bildrate: CAN prüft die Bildgrenzen und berücksichtigt die Einstellung zur Bildratenumrechnung.");
            else
            {
                var review = CutlistImportReview.Analyze(document, duration, context.Analysis);
                if (review.FrameRateNotice is { } frameRateNotice) reasons.Add(frameRateNotice);
                if (review.FrameRateMismatch) applicable = false;
                if (review.Fragment is not null) reasons.Add("Kurzer Endbereich: CAN prüft die Bildgrenzen beim Laden.");
            }
            if (document.Cuts.Count == 0) reasons.Add("Die geplante Ausgabe ist leer (gesamten Film entfernen).");
            return new CutlistResultRow
            {
                Local = candidate,
                Document = document,
                CutlistFileName = fileName,
                RecordingMatch = isAlternative ? match : CutlistRecordingMatch.Exact,
                Finding = !applicable ? "Widerspruch" : isAlternative
                    ? AlternativeFinding(match, quality, new CutlistSearchResult { CutlistFileName = fileName }.DisplayFormat) :
                    reasons.Count == 0 ? "Plausibel passend" : "Unklar",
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
                CutlistFileName = fileName,
                Finding = durationMismatch ? "Widerspruch" : "Nicht verarbeitbar",
                CanLoad = false,
                _reason = error.Message
            };
        }
    }
}

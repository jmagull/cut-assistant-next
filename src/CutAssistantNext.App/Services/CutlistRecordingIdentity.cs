using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace CutAssistantNext.App.Services;

internal enum CutlistRecordingMatch
{
    Unclear,
    Different,
    Exact,
    AlternativeQuality,
    AlternativeContainer,
    AlternativeQualityAndContainer,
    IndividualizedAlternative,
    IndividualizedAlternativeQuality
}

internal static partial class CutlistRecordingIdentity
{
    private const string OtrMarker = "_TVOON_DE";
    private const string CutlistExtension = ".cutlist";
    private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();
    private static readonly Format[] Formats =
    [
        new(".HQ.avi", "HQ", "avi"), new(".HQ.mp4", "HQ", "mp4"),
        new(".HD.mp4", "HD", "mp4"), new(".HD.avi", "HD", "avi"),
        new(".avi", "Standard", "avi"),
        new(".mpg.HQ.avi", "HQ", "avi"), new(".mpg.HD.avi", "HD", "avi")
    ];

    [GeneratedRegex(@"^(?<title>.+)_(?<date>[0-9]{2}\.[0-9]{2}\.[0-9]{2})_(?<time>[0-9]{2}-[0-9]{2})_[^_\s]+_(?<minutes>[0-9]+)_TVOON_DE$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking, 1000)]
    private static partial Regex OtrStemPattern();

    // Search only: the complete broadcast stem precedes an optional, terminal
    // OTR user identifier. Keep the stricter recording identity separate.
    [GeneratedRegex(@"^(?<stem>(?<title>.+)_(?<date>[0-9]{2}\.[0-9]{2}\.[0-9]{2})_(?<time>[0-9]{2}-[0-9]{2})_[^_\s]+_(?<minutes>[0-9]+)_TVOON_[A-Za-z0-9]+)(?:_user(?<user>[0-9]+))?\.(?<suffix>[A-Za-z0-9]+(?:\.[A-Za-z0-9]+){0,2})$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking, 1000)]
    private static partial Regex SearchRecordingPattern();

    internal static string? IndividualizedSearchText(string fileName) =>
        ParseSearchRecording(Path.GetFileName(fileName)) is { UserId: not null } recording ? recording.Stem : null;

    internal static CutlistRecordingMatch CompareSearchCandidate(string sourcePath, string? candidatePath, out string? candidateQuality)
    {
        var source = Path.GetFileName(sourcePath);
        var candidate = Path.GetFileName(candidatePath);
        if (ParseSearchRecording(source) is not { UserId: not null } recording)
            return Compare(sourcePath, candidatePath, out candidateQuality);

        candidateQuality = null;
        if (ParseSearchRecording(candidate) is not { } other) return CutlistRecordingMatch.Unclear;
        if (!Same(recording.Stem, other.Stem)) return CutlistRecordingMatch.Different;
        if (Same(source, candidate)) return CutlistRecordingMatch.Exact;
        // Same broadcast is not the same recording, even when quality and size agree.
        if (Same(recording.Quality, other.Quality)) return CutlistRecordingMatch.IndividualizedAlternative;
        candidateQuality = other.Quality ?? "Standard";
        return CutlistRecordingMatch.IndividualizedAlternativeQuality;
    }

    internal static CutlistRecordingMatch CompareSearchCandidate(string sourcePath, string? candidatePath) =>
        CompareSearchCandidate(sourcePath, candidatePath, out _);

    // Search compatibility must never substitute for the concrete offered filename.
    internal static CutlistRecordingMatch CompareOfferedSource(string currentPath, string? offered, string? original) =>
        IndividualizedSearchText(currentPath) is not null
            ? (Same(Path.GetFileName(offered), Path.GetFileName(original)) && IsFileName(Path.GetFileName(original))
                ? CutlistRecordingMatch.Exact : CutlistRecordingMatch.Different)
            : Compare(offered ?? string.Empty, original);

    internal static string? SearchDisplayFormat(string cutlistFileName)
    {
        if (ParseSearchRecording(CutlistSourceName(cutlistFileName)) is not { } recording) return null;
        var quality = recording.Quality;
        if (Same(quality, "HQ") || Same(quality, "HD")) quality = quality!.ToUpperInvariant();
        return recording.Container.ToUpperInvariant() + (quality is null ? "" : " " + quality);
    }

    internal static bool IsIndividualizedAlternative(CutlistRecordingMatch match) =>
        match is CutlistRecordingMatch.IndividualizedAlternative or CutlistRecordingMatch.IndividualizedAlternativeQuality;

    internal static IReadOnlyList<string> SearchVariants(string fileName, bool includeOtherQualities)
    {
        var name = Path.GetFileName(fileName);
        if (ParseOtr(name) is not { } recording) return [];
        return Formats.Where(format => includeOtherQualities || format.Quality == recording.Format.Quality)
            .Select(format => recording.Stem + format.Suffix)
            .Where(variant => !Same(name, variant)).ToArray();
    }

    internal static bool IsAlternative(CutlistRecordingMatch match) =>
        match is CutlistRecordingMatch.AlternativeContainer or CutlistRecordingMatch.IndividualizedAlternative || ChangesQuality(match);

    internal static bool ChangesQuality(CutlistRecordingMatch match) =>
        match is CutlistRecordingMatch.AlternativeQuality or CutlistRecordingMatch.AlternativeQualityAndContainer
            or CutlistRecordingMatch.IndividualizedAlternativeQuality;

    internal static bool CanOffer(CutlistRecordingMatch match, bool includeOtherQualities) =>
        match is CutlistRecordingMatch.Exact or CutlistRecordingMatch.AlternativeContainer or CutlistRecordingMatch.IndividualizedAlternative ||
        (includeOtherQualities && ChangesQuality(match));

    internal static string CutlistSourceName(string cutlistFileName) =>
        cutlistFileName.EndsWith(CutlistExtension, StringComparison.OrdinalIgnoreCase)
            ? cutlistFileName[..^CutlistExtension.Length] : string.Empty;

    internal static CutlistRecordingMatch Compare(string sourcePath, string? candidatePath) =>
        Compare(sourcePath, candidatePath, out _);

    internal static CutlistRecordingMatch Compare(string sourcePath, string? candidatePath, out string? candidateQuality)
    {
        candidateQuality = null;
        var source = Path.GetFileName(sourcePath);
        var candidate = Path.GetFileName(candidatePath);
        if (!IsFileName(source) || !IsFileName(candidate)) return CutlistRecordingMatch.Unclear;

        if (!IsOtrName(source!) && !IsOtrName(candidate!))
            return Same(source, candidate) ? CutlistRecordingMatch.Exact : CutlistRecordingMatch.Different;

        var recording = ParseOtr(source);
        var other = ParseOtr(candidate);
        if (recording is null || other is null) return CutlistRecordingMatch.Unclear;
        if (!Same(recording.Stem, other.Stem)) return CutlistRecordingMatch.Different;
        var sameContainer = recording.Format.Container == other.Format.Container;
        if (recording.Format.Quality != other.Format.Quality)
        {
            candidateQuality = other.Format.Quality;
            return sameContainer ? CutlistRecordingMatch.AlternativeQuality : CutlistRecordingMatch.AlternativeQualityAndContainer;
        }

        return sameContainer ? CutlistRecordingMatch.Exact : CutlistRecordingMatch.AlternativeContainer;
    }

    private static bool IsFileName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name is not "." and not ".." &&
        name.IndexOfAny(InvalidFileNameChars) < 0;

    private static bool IsOtrName(string name) =>
        name.Contains(OtrMarker + ".", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(OtrMarker, StringComparison.OrdinalIgnoreCase);

    private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static OtrRecording? ParseOtr(string? fileName)
    {
        if (!IsFileName(fileName)) return null;
        foreach (var format in Formats)
        {
            if (!fileName!.EndsWith(format.Suffix, StringComparison.OrdinalIgnoreCase)) continue;
            var stem = fileName[..^format.Suffix.Length];
            if (!stem.EndsWith(OtrMarker, StringComparison.OrdinalIgnoreCase)) continue;

            var match = OtrStemPattern().Match(stem);
            if (ValidBroadcast(match))
                return new(stem, format);
        }

        return null;
    }

    private static SearchRecording? ParseSearchRecording(string? fileName)
    {
        if (!IsFileName(fileName)) return null;
        var match = SearchRecordingPattern().Match(fileName!);
        if (!ValidBroadcast(match)) return null;
        var suffix = match.Groups["suffix"].Value.Split('.');
        if (suffix.Length == 3 && !Same(suffix[0], "mpg")) return null;
        return new(match.Groups["stem"].Value,
            match.Groups["user"].Success ? match.Groups["user"].Value : null,
            suffix.Length == 1 ? null : suffix[^2], suffix[^1]);
    }

    private static bool ValidBroadcast(Match match) =>
        match.Success && match.Groups["title"].Value.Any(character => character != '_' && !char.IsWhiteSpace(character)) &&
        DateOnly.TryParseExact("20" + match.Groups["date"].Value, "yyyy.MM.dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _) &&
        TimeOnly.TryParseExact(match.Groups["time"].Value, "HH-mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _) &&
        int.TryParse(match.Groups["minutes"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes) &&
        minutes > 0;

    private sealed record SearchRecording(string Stem, string? UserId, string? Quality, string Container);
    private sealed record OtrRecording(string Stem, Format Format);
    private sealed record Format(string Suffix, string Quality, string Container);
}

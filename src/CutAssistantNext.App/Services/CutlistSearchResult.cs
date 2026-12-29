namespace CutAssistantNext.App.Services;

internal sealed class CutlistSearchResult
{
    public string Id { get; init; } =
        string.Empty;

    public string CutlistFileName { get; init; } =
        string.Empty;

    public string Rating { get; init; } =
        string.Empty;

    public string RatingCount { get; init; } =
        string.Empty;

    public string RatingByAuthor { get; init; } =
        string.Empty;

    public string Author { get; init; } =
        string.Empty;

    public string SuggestedMovieName { get; init; } =
        string.Empty;

    public string UserComment { get; init; } =
        string.Empty;

    public string ActualContent { get; init; } =
        string.Empty;
    public string Cuts { get; init; } =
        string.Empty;

    public string Duration { get; init; } =
        string.Empty;

    // Registered downloads; the legacy XML response does not supply the total download count.
    public string DownloadCount { get; init; } =
        string.Empty;

    public string Errors { get; init; } =
        string.Empty;
    public string DisplayFormat
    {
        get
        {
            if (CutlistRecordingIdentity.SearchDisplayFormat(CutlistFileName) is { } format) return format;
            var container =
                CutlistFileName.EndsWith(
                    ".mp4.cutlist",
                    StringComparison.OrdinalIgnoreCase)
                    ? "MP4"
                    : CutlistFileName.EndsWith(
                        ".avi.cutlist",
                        StringComparison.OrdinalIgnoreCase)
                        ? "AVI"
                        : "Unbekannt";

            if (container == "Unbekannt")
            {
                return container;
            }

            var quality =
                CutlistFileName.EndsWith(
                    $".HQ.{container}.cutlist",
                    StringComparison.OrdinalIgnoreCase)
                    ? " HQ"
                    : CutlistFileName.EndsWith(
                        $".HD.{container}.cutlist",
                        StringComparison.OrdinalIgnoreCase)
                        ? " HD"
                        : string.Empty;

            return container + quality;
        }
    }
}

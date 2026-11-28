using System.Globalization;
using System.Net.Http;
using System.Xml;

namespace CutAssistantNext.App.Services;

internal static class CutlistServerSearch
{
    internal static async Task<CutlistSourceResult> SearchAsync(CutlistServerClient client, string url,
        string fileName, bool includeOtherQualities, CancellationToken token)
    {
        var primary = await client.SearchAsync(url, fileName, token);
        var alternatives = includeOtherQualities
            ? await Task.WhenAll(CutlistRecordingIdentity.OtherQualities(fileName).Select(query => SearchAlternativeAsync(query.FileName)))
            : [];

        var candidates = new List<(long Id, CutlistSearchResult Result, string? Quality)>();
        foreach (var result in primary.Concat(alternatives.SelectMany(response => response.Results)))
        {
            if (!long.TryParse(result.Id, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
                continue;

            var match = CutlistRecordingIdentity.Compare(fileName,
                CutlistRecordingIdentity.CutlistSourceName(result.CutlistFileName), out var quality);
            if (match == CutlistRecordingMatch.Exact ||
                (includeOtherQualities && match == CutlistRecordingMatch.AlternativeQuality))
                candidates.Add((id, result, quality));
        }

        // Prefer an exact candidate when the same ID appears in several responses.
        var rows = candidates.OrderBy(candidate => candidate.Quality is not null)
            .DistinctBy(candidate => candidate.Id)
            .Select(candidate => CutlistResultRow.FromServer(candidate.Result, url, candidate.Quality))
            .ToArray();
        var partial = alternatives.Any(response => response.Failed);
        var status = includeOtherQualities
            ? $"{rows.Length} Treffer ({rows.Count(row => row.IsAlternativeQuality)} alternativ)"
            : $"{rows.Length} Treffer";
        return new(rows, status + (partial ? " · Alternative Suche unvollständig" : ""), partial);

        async Task<(IReadOnlyList<CutlistSearchResult> Results, bool Failed)> SearchAlternativeAsync(string candidateName)
        {
            try { return (await client.SearchAsync(url, candidateName, token), false); }
            catch (Exception error) when (!token.IsCancellationRequested &&
                error is HttpRequestException or OperationCanceledException or XmlException)
            {
                return ([], true);
            }
        }
    }
}

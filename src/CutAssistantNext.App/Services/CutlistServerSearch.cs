using System.Globalization;
using System.Net.Http;
using System.Xml;

namespace CutAssistantNext.App.Services;

internal static class CutlistServerSearch
{
    internal static async Task<CutlistSourceResult> SearchAsync(CutlistServerClient client, string url,
        string fileName, bool includeOtherQualities, CancellationToken token)
    {
        var broadSearchText = CutlistRecordingIdentity.IndividualizedSearchText(fileName);
        var primary = await SearchVariantAsync(broadSearchText ?? fileName);
        token.ThrowIfCancellationRequested();
        var variants = broadSearchText is null ? CutlistRecordingIdentity.SearchVariants(fileName, includeOtherQualities) : [];
        var alternatives = await Task.WhenAll(variants
            .Select(SearchVariantAsync));
        token.ThrowIfCancellationRequested();

        var candidates = new List<(long Id, CutlistSearchResult Result, CutlistRecordingMatch Match, string? Quality)>();
        foreach (var result in primary.Results.Concat(alternatives.SelectMany(response => response.Results)))
        {
            if (!long.TryParse(result.Id, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
                continue;

            var match = CutlistRecordingIdentity.CompareSearchCandidate(fileName,
                CutlistRecordingIdentity.CutlistSourceName(result.CutlistFileName), out var quality);
            if (CutlistRecordingIdentity.CanOffer(match, includeOtherQualities))
                candidates.Add((id, result, match, quality));
        }

        // Prefer an exact candidate when the same ID appears in several responses.
        var rows = candidates.OrderBy(candidate => candidate.Match != CutlistRecordingMatch.Exact)
            .DistinctBy(candidate => candidate.Id)
            .Select(candidate => CutlistResultRow.FromServer(candidate.Result, url, candidate.Match, candidate.Quality))
            .ToArray();
        var failedAlternatives = alternatives.Count(response => response.Failed);
        if (primary.Failed && failedAlternatives == alternatives.Length)
            return new(rows, "Server-Suche fehlgeschlagen: keine Abfrage erfolgreich.", true);

        var alternativeCount = rows.Count(row => row.IsAlternative);
        var status = includeOtherQualities || alternativeCount > 0
            ? $"{rows.Length} Treffer ({alternativeCount} alternativ)"
            : $"{rows.Length} Treffer";
        if (primary.Failed) status += " · Suche unvollständig: Hauptabfrage fehlgeschlagen";
        if (failedAlternatives > 0)
            status += $" · Zusatzsuche unvollständig: {failedAlternatives} von {alternatives.Length} Zusatzabfragen fehlgeschlagen";
        return new(rows, status, primary.Failed || failedAlternatives > 0);

        async Task<(IReadOnlyList<CutlistSearchResult> Results, bool Failed)> SearchVariantAsync(string candidateName)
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

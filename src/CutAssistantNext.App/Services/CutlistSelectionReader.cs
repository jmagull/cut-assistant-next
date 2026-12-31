using System.IO;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed record CutlistImportDocument(CutlistDocument Document, string? LocalFilePath, CutlistRatingSource? ServerSource = null, byte[]? ServerBytes = null);

internal static class CutlistSelectionReader
{
    internal static async Task<CutlistImportDocument> ReadAsync(CutlistResultRow row, string currentFilePath,
        Func<string, string, CancellationToken, Task<byte[]>> download,
        CancellationToken cancellationToken = default)
    {
        if (!row.CanLoad) throw new InvalidOperationException("Diese Cutlist kann nicht übernommen werden.");
        if (row.Local is { } local)
        {
            var individualized = CutlistRecordingIdentity.IndividualizedSearchText(currentFilePath) is not null;
            if ((row.IsAlternative || individualized) &&
                (CutlistRecordingIdentity.CompareSearchCandidate(currentFilePath, row.Document?.General.ApplyToFile) != row.RecordingMatch ||
                 (individualized && CutlistRecordingIdentity.CompareOfferedSource(currentFilePath,
                     CutlistRecordingIdentity.CutlistSourceName(row.CutlistFileName), row.Document?.General.ApplyToFile) != CutlistRecordingMatch.Exact)))
                throw new InvalidDataException("Die lokale Cutlist lässt sich der geladenen Aufnahme nicht eindeutig zuordnen.");

            foreach (var path in local.Paths)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var bytes = await Task.Run(() => LocalCutlistDiscoveryService.ReadExactAsync(path, cancellationToken), cancellationToken)
                        .WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
                    if (bytes is not null && local.HasContent(bytes))
                    {
                        var localDocument = await Task.Run(local.ReadDocument, cancellationToken);
                        return new CutlistImportDocument(localDocument, path);
                    }
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException or TimeoutException) { }
            }
            throw new IOException("Die lokale Cutlist wurde seit der Suche geändert oder ist nicht mehr lesbar. Bitte erneut suchen.");
        }
        if (row.Server is null || row.ServerUrl is null) throw new InvalidOperationException("Die Herkunft der Cutlist fehlt.");
        var offered = CutlistRecordingIdentity.CutlistSourceName(row.CutlistFileName);
        var expected = row.RecordingMatch;
        if (CutlistRecordingIdentity.CompareSearchCandidate(currentFilePath, offered) != expected)
            throw new InvalidDataException("Der Server-Treffer lässt sich der geladenen Aufnahme nicht eindeutig zuordnen.");

        var serverBytes = await download(row.ServerUrl, row.Server.Id, cancellationToken);
        var document = await Task.Run(() => CutlistFileReader.ReadBytes(serverBytes), cancellationToken);
        var original = document.General.ApplyToFile;
        // A broad search must never let a different user/quality masquerade as
        // the chosen server entry. Only its concrete source filename is accepted.
        var documentMatch = CutlistRecordingIdentity.CompareOfferedSource(currentFilePath, offered, original);
        var mediaMatch = CutlistRecordingIdentity.CompareSearchCandidate(currentFilePath, original);
        if (documentMatch == CutlistRecordingMatch.Unclear || mediaMatch == CutlistRecordingMatch.Unclear)
            throw new InvalidDataException("Die Herkunft der heruntergeladenen Cutlist ist ungeklärt (ApplyToFile fehlt oder ist ungültig).");
        if (documentMatch != CutlistRecordingMatch.Exact || mediaMatch != expected)
            throw new InvalidDataException("Die heruntergeladene Cutlist nennt einen anderen Originaldateinamen als der Server-Treffer oder passt nicht zur geladenen Aufnahme.");

        return new CutlistImportDocument(document, null, CutlistRatingSource.Create(
            row.ServerUrl, row.Server.Id, row.Server.Author, row.Server.CutlistFileName), serverBytes);
    }
}

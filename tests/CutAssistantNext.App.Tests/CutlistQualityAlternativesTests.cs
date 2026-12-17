using CutAssistantNext.App.Services;

namespace CutAssistantNext.App.Tests;

public sealed class CutlistQualityAlternativesTests
{
    [Theory]
    [InlineData(".HQ.avi", ".HD.mp4", "HD")]
    [InlineData(".HD.mp4", ".HQ.avi", "HQ")]
    [InlineData(".avi", ".HD.mp4", "HD")]
    public void QueriesOnlyOtherQualitiesOfTheExactBroadcast(string original, string alternative, string quality)
    {
        const string stem = "Titel_26.11.09_20-15_sender_60_TVOON_DE";
        var file = stem + alternative;
        var queries = CutlistRecordingIdentity.SearchVariants(stem + original, includeOtherQualities: true);
        Assert.Contains(file, queries);
        Assert.DoesNotContain(stem + original, queries);
        Assert.DoesNotContain(file, CutlistRecordingIdentity.SearchVariants(stem + original, includeOtherQualities: false));
        Assert.Empty(CutlistRecordingIdentity.SearchVariants("Eigener.Film.HQ.avi", includeOtherQualities: true));
        var match = CutlistRecordingIdentity.Compare(stem + original, file, out var actualQuality);
        Assert.True(CutlistRecordingIdentity.ChangesQuality(match));
        Assert.Equal(quality, actualQuality);
        Assert.Equal(CutlistRecordingMatch.Different, CutlistRecordingIdentity.Compare(stem + original, file.Replace("20-15", "20-30")));
        var row = CutlistResultRow.FromServer(new CutlistSearchResult { Id = "42", CutlistFileName = file + ".cutlist" },
            "http://fixture.invalid/", match, actualQuality);
        Assert.True(row.IsAlternativeQuality);
        Assert.Contains("Dateigröße", row.Details);
    }
}

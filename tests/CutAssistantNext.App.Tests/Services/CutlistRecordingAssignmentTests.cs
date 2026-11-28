using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.IO;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistRecordingAssignmentTests
{
    private const string Stem = "CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE";
    // Ralf did not specify the complete extension of the VOXup recording.
    private const string Current = Stem + ".HQ.mp4";
    private const string WrongBroadcast = "CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_25.07.06_20-15_rtlnitro_45_TVOON_DE.mpg.HQ.avi";
    private const string Alternative = Stem + ".HD.mp4";
    private const string LocalUrl = "http://fixture.invalid/";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RalfsServerResponseOnlyOffersTheCurrentBroadcast(bool includeOtherQualities)
    {
        using var handler = new Fixture((name, download) => download ? Document(WrongBroadcast) : name switch
        {
            Current => Xml(
                ("20", Current + ".cutlist"), ("30", WrongBroadcast + ".cutlist"),
                ("42", WrongBroadcast), ("", Current), ("", Alternative),
                ("-1", Current), ("n/a", Current), ("50", null),
                ("52", Stem + ".unknown.mp4"), ("53", Alternative),
                ("20", Current), ("54", Current.Replace("26.11.26", "26.99.99")),
                ("55", "CSI_Miami_S10E10.HQ.mp4")),
            Alternative => Xml(("42", Alternative), ("99", WrongBroadcast), ("020", Alternative), ("53", Alternative)),
            _ => Xml()
        });
        using var http = new HttpClient(handler);
        var client = new CutlistServerClient(http);
        var model = new CutlistSearchResultsViewModel(Current);
        await model.SearchAsync(
            token => CutlistServerSearch.SearchAsync(client, LocalUrl, Current, includeOtherQualities, token),
            _ => Task.FromResult(new CutlistSourceResult([], "0 Treffer")), CancellationToken.None);

        Assert.True(await model.Ready);
        Assert.Null(model.SelectedResult);
        Assert.False(model.CanLoad);
        Assert.All(model.Results, row => Assert.True(row.CanLoad));
        var exact = Assert.Single(model.Results, row => !row.IsAlternativeQuality);
        Assert.Equal("20", exact.Server!.Id);
        Assert.Equal("Aufnahme zugeordnet", exact.Finding);
        Assert.Equal(Current + ".cutlist", exact.CutlistFileName);

        var requests = handler.Requests;
        Assert.Equal(Current, requests[0]);
        if (includeOtherQualities)
        {
            Assert.Equal(new[] { "42", "53" },
                model.Results.Where(row => row.IsAlternativeQuality).Select(row => row.Server!.Id).Order());
            Assert.All(model.Results.Where(row => row.IsAlternativeQuality), row => Assert.Equal("Alternative: HD", row.Finding));
            Assert.Equal(new[] { Stem + ".HD.avi", Alternative, Stem + ".avi", Stem + ".mpg.HD.avi" }.Order(),
                requests.Skip(1).Order());
        }
        else
        {
            Assert.Single(model.Results);
            Assert.Single(requests);
        }

        var error = await Assert.ThrowsAsync<InvalidDataException>(() =>
            CutlistSelectionReader.ReadAsync(exact, Current, client.DownloadBytesAsync));
        Assert.Contains("anderen Originaldateinamen", error.Message);
        Assert.Equal("download:20", handler.Requests[^1]);
    }

    [Theory]
    [InlineData("26.11.26", "26.11.25")]
    [InlineData("16-55", "17-40")]
    [InlineData("voxup", "rtlnitro")]
    [InlineData("_45_", "_46_")]
    [InlineData("S10E10", "S10E11")]
    public void EachIndependentBroadcastDifferenceExcludesTheCutlist(string original, string changed) =>
        Assert.Equal(CutlistRecordingMatch.Different, CutlistRecordingIdentity.Compare(Current, Current.Replace(original, changed)));

    [Theory]
    [InlineData("26.11.26", "26.02.30")]
    [InlineData("16-55", "24-00")]
    [InlineData("_voxup_", "__")]
    [InlineData("_voxup_", "_ _")]
    [InlineData("CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10", "__")]
    [InlineData("_45_", "_0_")]
    [InlineData("_45_", "_missing_")]
    [InlineData(".HQ.mp4", ".mpg.HD.avi.mp4")]
    public void InvalidOtrFieldsAreUnclearEvenWhenTheNamesMatchVerbatim(string original, string changed)
    {
        var invalid = Current.Replace(original, changed);
        Assert.Equal(CutlistRecordingMatch.Unclear, CutlistRecordingIdentity.Compare(invalid, invalid));
        Assert.Empty(CutlistRecordingIdentity.OtherQualities(invalid));
    }

    [Theory]
    [InlineData(".mpg.HQ.avi", ".HQ.avi", "Exact")]
    [InlineData(".mpg.HD.avi", ".HD.avi", "Exact")]
    [InlineData(".mpg.HQ.avi", ".HD.mp4", "AlternativeQuality")]
    [InlineData(".HQ.mp4", ".mpg.HD.avi", "AlternativeQuality")]
    [InlineData(".HD.mp4", ".HD.avi", "Different")]
    [InlineData(".HQ.mp4", ".hq.MP4", "Exact")]
    public void DistinguishesHistoricalSuffixesQualitiesAndContainers(string source, string candidate, string expected) =>
        Assert.Equal(expected, CutlistRecordingIdentity.Compare(Stem + source, Stem + candidate).ToString());

    [Theory]
    [InlineData("")]
    [InlineData("CSI_S10E10.mp4")]
    [InlineData(Stem + ".mpg.HQ.avi")]
    [InlineData(Alternative)]
    public async Task ValidServerNameCannotHideAnUnclearOrDifferentDownload(string applyTo)
    {
        var row = CutlistResultRow.FromServer(new() { Id = "20", CutlistFileName = Current + ".cutlist" }, LocalUrl);
        await Assert.ThrowsAsync<InvalidDataException>(() => CutlistSelectionReader.ReadAsync(row, Current,
            (_, _, _) => Task.FromResult(Encoding.UTF8.GetBytes(Document(applyTo)))));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task VerifiedDownloadAndBatchCutlistUseTheSameRanges(bool alternative)
    {
        var offered = alternative ? Alternative : Current;
        var row = CutlistResultRow.FromServer(new() { Id = "42", CutlistFileName = offered + ".cutlist" },
            LocalUrl, alternative ? "HD" : null);
        var imported = await CutlistSelectionReader.ReadAsync(row, Current,
            (_, _, _) => Task.FromResult(Encoding.UTF8.GetBytes(Document(offered))));
        var duration = TimeSpan.FromMinutes(45);
        var analysis = new MediaAnalysisResult("mp4", null, 100_000, duration,
            [new(0, "h264", null, null, null, null, null, 25, null)], []);
        var review = CutlistImportReview.Analyze(imported.Document, duration, analysis);
        Assert.False(review.FrameRateMismatch);
        var path = Path.Combine(Path.GetTempPath(), "can-batch-assignment-" + Guid.NewGuid().ToString("N") + ".cutlist");
        try
        {
            CutlistFileWriter.WriteSafely(path, imported.Document);
            Assert.Equal(!alternative, BatchCutlistRequirement.Matches(path, Current, analysis.FileSizeBytes, review.Plan));
            Assert.False(BatchCutlistRequirement.Matches(path, WrongBroadcast, analysis.FileSizeBytes, review.Plan));
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public async Task NonOtrSearchUsesOnlyTheExactBasename()
    {
        const string movie = "Privater Film & Test.mp4";
        using var handler = new Fixture((_, _) => Xml(("1", movie), ("2", "Privater Film & Test.avi")));
        using var http = new HttpClient(handler);
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, movie, true, CancellationToken.None);
        Assert.Equal(movie, Assert.Single(handler.Requests));
        Assert.Equal("1", Assert.Single(result.Rows).Server!.Id);
    }

    [Theory]
    [InlineData(Current, null)]
    [InlineData("", "ungeklärt")]
    [InlineData(WrongBroadcast, "anderen Originaldateinamen")]
    [InlineData("Umbenannte_Quelle.HQ.mp4", "ungeklärt")]
    public void LocalFilePickerRequiresExplicitConsentForTemplateUse(string applyTo, string? prompt)
    {
        var calls = 0;
        bool Decline(string message)
        {
            calls++;
            Assert.NotNull(prompt);
            Assert.Contains(prompt, message);
            Assert.Contains("als Vorlage laden", message);
            return false;
        }

        Assert.Equal(prompt is null, LocalCutlistImport.ConfirmAssignment(Current, applyTo, Decline));
        Assert.Equal(prompt is null ? 0 : 1, calls);
        Assert.True(LocalCutlistImport.ConfirmAssignment(Current, applyTo, _ => true));
    }

    private static string Xml(params (string Id, string? Name)[] rows) =>
        new XElement("cutlists", rows.Select(row => new XElement("cutlist", new XElement("id", row.Id),
            row.Name is null ? null : new XElement("name", row.Name),
            new XElement("filename", "Ausgabevorschlag S10E10")))).ToString();

    private static string Document(string original) => $"""
        [General]
        ApplyToFile={original}
        OriginalFileSizeBytes=100000
        FramesPerSecond=25
        NoOfCuts=1
        [Info]
        RatingByAuthor=5
        [Cut0]
        Start=60
        Duration=1200
        """;

    private sealed class Fixture(Func<string, bool, string> respond) : HttpMessageHandler
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> _requests = new();
        internal string[] Requests => _requests.ToArray();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            var uri = request.RequestUri!;
            var download = uri.AbsolutePath == "/getfile.php";
            Assert.Equal(download ? "/getfile.php" : "/getxml.php", uri.AbsolutePath);
            var prefix = download ? "?id=" : "?name=";
            Assert.StartsWith(prefix, uri.Query);
            var key = Uri.UnescapeDataString(uri.Query[prefix.Length..]);
            _requests.Enqueue(download ? "download:" + key : key);
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(respond(key, download)) });
        }
    }
}

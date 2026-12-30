using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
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
    [InlineData("", false)]
    [InlineData(",\"IncludeOtherQualities\":true", false)]
    [InlineData(",\"IncludeOtherQualities\":false", false)]
    [InlineData("", true)]
    [InlineData(",\"IncludeOtherQualities\":true", true)]
    [InlineData(",\"IncludeOtherQualities\":false", true)]
    public async Task AllQualitiesAppearFromBothSourcesRegardlessOfLegacySettings(string optionJson, bool individualized)
    {
        const string panem = "Die_Tribute_von_Panem_-_The_Ballad_of_Songbirds_and_Snakes_26.11.29_20-15_4plus_150_TVOON_DE";
        var hd = panem + (individualized ? "_user1230331.HQk.mp4" : ".HD.mp4");
        var hq = panem + (individualized ? "_user2338227.HQ.mp4" : ".HQ.mp4");
        using var handler = new Fixture((name, download) => download ? Document(hq) :
            name == (individualized ? panem : hq) ? Xml(("42", hq + ".cutlist")) : Xml());
        using var http = new HttpClient(handler);
        var client = new CutlistServerClient(http);
        var model = new CutlistSearchResultsViewModel(hd);
        var local = new LocalCutlistDiscoveryService();
        var directory = Directory.CreateTempSubdirectory("can-panem-");
        try
        {
            var settingsPath = Path.Combine(directory.FullName, "cutlist-server-settings.json");
            await File.WriteAllTextAsync(settingsPath, "{\"PersonalServerUrl\":\"" + LocalUrl + "\"" + optionJson + "}");
            var settings = new CutlistServerSettingsStore(settingsPath).Load();
            Assert.NotNull(settings);
            Assert.Equal(LocalUrl, settings.PersonalServerUrl);
            var localPath = Path.Combine(directory.FullName, hq + ".cutlist");
            var contents = Encoding.UTF8.GetBytes(Document(hq));
            await File.WriteAllBytesAsync(localPath, contents);
            var analysis = new MediaAnalysisResult("mp4", null, 200_000, TimeSpan.FromMinutes(150),
                [new(0, "h264", null, 1920, 1080, null, null, 25, null)], []);
            var context = new CutlistMediaContext(Path.Combine(directory.FullName, hd), analysis, 1);
            await model.SearchAsync(
                token => CutlistServerSearch.SearchAsync(client, settings.PersonalServerUrl, hd, token),
                token => local.SearchAsync(context, null, token), CancellationToken.None);

            Assert.True(await model.Ready);
            Assert.Equal("1 Treffer (1 alternativ)", model.ServerStatus);
            Assert.Equal(model.ServerStatus, model.LocalStatus);

            Assert.Equal(new[] { "Lokal", "Server" }, model.Results.Select(row => row.Source).Order());
            Assert.All(model.Results, row =>
            {
                Assert.True(row.IsAlternativeQuality);
                Assert.True(row.CanLoad);
                Assert.Equal(individualized ? "Vorlage: MP4 HQ" : "Alternative: HQ", row.Finding);
                Assert.Equal("MP4 HQ", row.DisplayFormat);
            });
            var localRow = Assert.Single(model.Results, row => row.Source == "Lokal");
            var importedLocal = await CutlistSelectionReader.ReadAsync(localRow, context.FilePath, client.DownloadBytesAsync);
            Assert.Equal(localPath, importedLocal.LocalFilePath);
            Assert.Equal(hq, importedLocal.Document.General.ApplyToFile);
            Assert.True(LocalCutlistImport.ConfirmAssignment(context.FilePath, importedLocal.Document.General.ApplyToFile,
                _ => throw new InvalidOperationException("The quality confirmation was already shown."), confirmedAlternative: true));
            Assert.Equal(contents, await File.ReadAllBytesAsync(localPath));

            var serverRow = Assert.Single(model.Results, row => row.Source == "Server");
            var importedServer = await CutlistSelectionReader.ReadAsync(serverRow, context.FilePath, client.DownloadBytesAsync);
            Assert.Equal(hq, importedServer.Document.General.ApplyToFile);
            Assert.Equal("42", serverRow.Server!.Id);
            Assert.Null(importedServer.LocalFilePath);
        }
        finally { directory.Delete(recursive: true); }
    }

    [Fact]
    public async Task RalfsServerResponseOnlyOffersTheCurrentBroadcast()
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
            token => CutlistServerSearch.SearchAsync(client, LocalUrl, Current, token),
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
        Assert.Equal(new[] { "42", "53" },
            model.Results.Where(row => row.IsAlternativeQuality).Select(row => row.Server!.Id).Order());
        Assert.All(model.Results.Where(row => row.IsAlternativeQuality), row => Assert.Equal("Alternative: HD", row.Finding));
        Assert.Equal(new[] { Stem + ".HQ.avi", Stem + ".mpg.HQ.avi", Stem + ".HD.avi", Alternative, Stem + ".avi",
            Stem + ".mpg.HD.avi" }.Order(), requests.Skip(1).Order());

        var error = await Assert.ThrowsAsync<InvalidDataException>(() =>
            CutlistSelectionReader.ReadAsync(exact, Current, client.DownloadBytesAsync));
        Assert.Contains("anderen Originaldateinamen", error.Message);
        Assert.Equal("download:20", handler.Requests[^1]);
    }

    [Theory]
    [InlineData(".HQ.mp4", ".mpg.HQ.avi", ".HQ.avi")]
    [InlineData(".mpg.HQ.avi", ".HQ.mp4", ".HQ.mp4")]
    public async Task SameQualityContainerAlternativeLoadsAlongsideOtherQualityFromBothSources(
        string currentSuffix, string offeredSuffix, string documentSuffix)
    {
        var current = Stem + currentSuffix;
        var offered = Stem + offeredSuffix;
        var original = Stem + documentSuffix;
        using var handler = new Fixture((name, download) => download ? Document(original) :
            name == offered ? Xml(("42", offered), ("30", WrongBroadcast), ("90", Alternative)) : Xml());
        using var http = new HttpClient(handler);
        var client = new CutlistServerClient(http);
        var directory = Directory.CreateTempSubdirectory("can-container-");
        try
        {
            var localPath = Path.Combine(directory.FullName, offered + ".cutlist");
            await File.WriteAllBytesAsync(localPath, Encoding.UTF8.GetBytes(Document(original)));
            await File.WriteAllBytesAsync(Path.Combine(directory.FullName, Alternative + ".cutlist"), Encoding.UTF8.GetBytes(Document(Alternative)));
            var analysis = new MediaAnalysisResult("mp4", null, 200_000, TimeSpan.FromMinutes(45),
                [new(0, "h264", null, 1920, 1080, null, null, 25, null)], []);
            var context = new CutlistMediaContext(Path.Combine(directory.FullName, current), analysis, 1);
            var server = await CutlistServerSearch.SearchAsync(client, LocalUrl, current, CancellationToken.None);
            var local = await new LocalCutlistDiscoveryService().SearchAsync(context, null);
            Assert.Equal("2 Treffer (2 alternativ)", server.Status);
            Assert.Equal(server.Status, local.Status);
            Assert.Single(server.Rows, row => row.IsAlternativeQuality);
            Assert.Single(local.Rows, row => row.IsAlternativeQuality);
            foreach (var row in new[] { Assert.Single(server.Rows, row => !row.IsAlternativeQuality),
                Assert.Single(local.Rows, row => !row.IsAlternativeQuality) })
            {
                Assert.Equal(CutlistRecordingMatch.AlternativeContainer, row.RecordingMatch);
                Assert.False(row.IsAlternativeQuality);
                Assert.StartsWith("Alternative: ", row.Finding);
                Assert.Contains("Anderer Container", row.Details);
                var imported = await CutlistSelectionReader.ReadAsync(row, context.FilePath, client.DownloadBytesAsync);
                Assert.Equal(original, imported.Document.General.ApplyToFile);
            }
        }
        finally { directory.Delete(recursive: true); }
    }

    [Theory]
    [InlineData("http")]
    [InlineData("xml")]
    [InlineData("timeout")]
    public async Task MainQueryFailureKeepsVerifiedAlternativesAndDeduplicatesByNumericId(string failure)
    {
        using var handler = new Fixture((name, _) => name switch
        {
            Current => failure switch
            {
                "xml" => "<cutlists>",
                "timeout" => throw new TaskCanceledException(),
                _ => throw new HttpRequestException("503")
            },
            Alternative => Xml(("42", Alternative), ("30", WrongBroadcast), ("20", Alternative)),
            Stem + ".HQ.avi" => Xml(("020", Current), ("042", Alternative)),
            Stem + ".avi" => throw new HttpRequestException("503"),
            _ => Xml()
        });
        using var http = new HttpClient(handler);
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, Current, CancellationToken.None);

        Assert.True(result.HasIssue);
        Assert.Contains("Hauptabfrage fehlgeschlagen", result.Status);
        Assert.Contains("1 von 6 Zusatzabfragen fehlgeschlagen", result.Status);
        Assert.Contains("2 Treffer (1 alternativ)", result.Status);
        Assert.Equal("020", Assert.Single(result.Rows, row => !row.IsAlternative).Server!.Id);
        Assert.Equal(Alternative + ".cutlist", Assert.Single(result.Rows, row => row.IsAlternative).CutlistFileName);
    }

    [Fact]
    public async Task AllQueryFailuresAreReportedAsFailureRatherThanAnEmptySuccess()
    {
        using var handler = new Fixture((_, _) => throw new HttpRequestException("503"));
        using var http = new HttpClient(handler);
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, Current, CancellationToken.None);

        Assert.True(result.HasIssue);
        Assert.Empty(result.Rows);
        Assert.Contains("keine Abfrage erfolgreich", result.Status);
        Assert.Equal(7, handler.Requests.Length);
    }

    [Fact]
    public async Task UserCancellationDoesNotStartAdditionalQueriesAfterMainQuery()
    {
        using var cancellation = new CancellationTokenSource();
        using var handler = new Fixture((_, _) =>
        {
            cancellation.Cancel();
            return Xml();
        });
        using var http = new HttpClient(handler);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CutlistServerSearch.SearchAsync(new(http), LocalUrl, Current, cancellation.Token));
        Assert.Equal(Current, Assert.Single(handler.Requests));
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
        Assert.Empty(CutlistRecordingIdentity.SearchVariants(invalid));
    }

    [Theory]
    [InlineData(".mpg.HQ.avi", ".HQ.avi", "Exact")]
    [InlineData(".mpg.HD.avi", ".HD.avi", "Exact")]
    [InlineData(".mpg.HQ.avi", ".HD.mp4", "AlternativeQualityAndContainer")]
    [InlineData(".HQ.mp4", ".mpg.HD.avi", "AlternativeQualityAndContainer")]
    [InlineData(".HD.mp4", ".HD.avi", "AlternativeContainer")]
    [InlineData(".HQ.avi", ".HQ.mp4", "AlternativeContainer")]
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
            LocalUrl, alternative ? CutlistRecordingMatch.AlternativeQuality : CutlistRecordingMatch.Exact,
            alternative ? "HD" : null);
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
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, movie, CancellationToken.None);
        Assert.Equal(movie, Assert.Single(handler.Requests));
        Assert.Equal("1", Assert.Single(result.Rows).Server!.Id);
    }

    [Theory]
    [InlineData("Unwrapping_Christmas_-_Eine_Weihnachtsgala_fuer_Olivia_26.12.27_23-40_srtl_95_TVOON_DE", "1230331", ".HQk.mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_AT", "7", ".HD.mp4")]
    [InlineData("Titel_user123_Film_26.12.27_23-40_srtl_95_TVOON_CH", "000123456789012345678901", ".NEWQUALITY.avi")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_GBR", "12", ".mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_NL", "2468", ".mpg.HQ.avi")]
    public async Task IndividualizedSearchSendsExactlyOneUnmodifiedBroadcastStem(string stem, string id, string suffix)
    {
        var source = stem + "_user" + id + suffix;
        using var handler = new Fixture((name, _) => Xml(("42", source)));
        using var http = new HttpClient(handler);
        Assert.Equal(stem, CutlistRecordingIdentity.IndividualizedSearchText(source));
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, source, CancellationToken.None);
        Assert.Equal(stem, Assert.Single(handler.Requests));
        var row = Assert.Single(result.Rows);
        Assert.Equal(source + ".cutlist", row.CutlistFileName);
        Assert.Equal(CutlistRecordingMatch.Exact, row.RecordingMatch);
    }

    [Theory]
    [InlineData("Film_user123.mp4")]
    [InlineData("Film_user123_26.12.27_23-40_srtl_95_TVOON_DE.HQ.mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_DE_userXYZ.HQk.mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_DE_user.HQk.mp4")]
    [InlineData("Film_26.02.30_23-40_srtl_95_TVOON_DE_user123.HQk.mp4")]
    [InlineData("Film_26.12.27_24-40_srtl_95_TVOON_DE_user123.HQk.mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_0_TVOON_DE_user123.HQk.mp4")]
    [InlineData("Film_26.12.27_23-40_srtl_95_TVOON_DE_user123.HQk.mp4.extra")]
    public async Task AmbiguousUserTextNeverTruncatesSearch(string source)
    {
        Assert.Null(CutlistRecordingIdentity.IndividualizedSearchText(source));
        using var handler = new Fixture((_, _) => Xml());
        using var http = new HttpClient(handler);
        await CutlistServerSearch.SearchAsync(new(http), LocalUrl, source, CancellationToken.None);
        Assert.Equal(source, handler.Requests[0]);
    }

    [Fact]
    public async Task IndividualizedSearchIncludesAllQualitiesOfTheBroadcastAndDeduplicatesWithoutChangingIdentity()
    {
        var current = Stem + "_user1230331.HQk.mp4";
        var otherUser = Stem + "_user2338227.HQk.mp4";
        var otherQuality = Stem + "_user9.HD.mp4";
        var classic = Stem + ".HQk.mp4";
        using var handler = new Fixture((_, _) => Xml(
            ("42", otherUser), ("042", current), ("43", otherUser), ("043", otherUser),
            ("44", otherQuality), ("45", classic), ("46", Other("16-55", "17-55")),
            ("47", Other("26.11.26", "26.11.25")), ("48", Other("voxup", "rtl")),
            ("49", Other("_45_", "_46_")), ("50", Other("S10E10", "S10E11")),
            ("51", Other("TVOON_DE", "TVOON_AT")), ("52", Stem + "_userABC.HQk.mp4"),
            ("0", otherUser), ("bad", current)));
        using var http = new HttpClient(handler);
        var result = await CutlistServerSearch.SearchAsync(new(http), LocalUrl, current, CancellationToken.None);
        Assert.Equal(Stem, Assert.Single(handler.Requests));
        Assert.False(result.HasIssue);
        Assert.Equal(4, result.Rows.Count);
        Assert.Equal(current + ".cutlist", Assert.Single(result.Rows, row => !row.IsAlternative).CutlistFileName);
        var sameQuality = Assert.Single(result.Rows, row => row.Server!.Id == "43");
        Assert.Equal(CutlistRecordingMatch.IndividualizedAlternative, sameQuality.RecordingMatch);
        Assert.False(sameQuality.IsAlternativeQuality);
        Assert.Equal("MP4 HQk", sameQuality.DisplayFormat);
        Assert.StartsWith("Vorlage:", sameQuality.Finding);
        Assert.Contains("Zeitachse", sameQuality.Details);
        Assert.Contains(result.Rows, row => row.CutlistFileName == classic + ".cutlist" && row.IsAlternative);
        Assert.Single(result.Rows, row => row.IsAlternativeQuality);
        Assert.Equal(CutlistRecordingMatch.Different, CutlistRecordingIdentity.Compare(current, otherUser));
        Assert.Empty(CutlistRecordingIdentity.SearchVariants(current));

        string Other(string oldValue, string newValue) => otherUser.Replace(oldValue, newValue, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("_user2338227.HQk.mp4")]
    [InlineData("_user9.HD.mp4")]
    [InlineData(".HQk.mp4")]
    public async Task IndividualizedSearchTemplateDownloadKeepsOriginalNameAndCannotMatchCurrentLocalCutlist(string suffix)
    {
        var current = Stem + "_user1230331.HQk.mp4";
        var offered = Stem + suffix;
        using var handler = new Fixture((_, download) => download ? Document(offered) : Xml(("42", offered)));
        using var http = new HttpClient(handler);
        var client = new CutlistServerClient(http);
        var result = await CutlistServerSearch.SearchAsync(client, LocalUrl, current, CancellationToken.None);
        var row = Assert.Single(result.Rows);
        Assert.True(row.IsAlternative);
        var imported = await CutlistSelectionReader.ReadAsync(row, current, client.DownloadBytesAsync);
        Assert.Equal(offered, imported.Document.General.ApplyToFile);
        Assert.Null(imported.LocalFilePath);
        Assert.Equal(new[] { Stem, "download:42" }, handler.Requests);
        var duration = TimeSpan.FromMinutes(45);
        var analysis = new MediaAnalysisResult("mp4", null, 100000, duration,
            [new(0, "h264", null, null, null, null, null, 25, null)], []);
        var review = CutlistImportReview.Analyze(imported.Document, duration, analysis);
        var path = Path.Combine(Path.GetTempPath(), "can-user-template-" + Guid.NewGuid().ToString("N") + ".cutlist");
        try
        {
            CutlistFileWriter.WriteSafely(path, imported.Document);
            Assert.False(BatchCutlistRequirement.Matches(path, current, analysis.FileSizeBytes, review.Plan));
            Assert.False(LocalCutlistImport.CanOverwriteSource(path, CutlistRecordingIdentity.Compare(current, offered),
                false, (true, null), "Ich", "Ich", Path.GetDirectoryName(path)));
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData("_user1230331.HQk.mp4")]
    [InlineData("_user9999.HQk.mp4")]
    [InlineData("_user2338227.HD.mp4")]
    [InlineData(".HQk.mp4")]
    [InlineData("")]
    public async Task IndividualizedSearchRejectsDownloadThatDoesNotMatchTheSelectedSource(string suffix)
    {
        var current = Stem + "_user1230331.HQk.mp4";
        var offered = Stem + "_user2338227.HQk.mp4";
        var original = suffix.Length == 0 ? "" : Stem + suffix;
        var row = CutlistResultRow.FromServer(new() { Id = "42", CutlistFileName = offered + ".cutlist" }, LocalUrl,
            CutlistRecordingIdentity.CompareSearchCandidate(current, offered));
        await Assert.ThrowsAsync<InvalidDataException>(() => CutlistSelectionReader.ReadAsync(row, current,
            (_, _, _) => Task.FromResult(Encoding.UTF8.GetBytes(Document(original)))));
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

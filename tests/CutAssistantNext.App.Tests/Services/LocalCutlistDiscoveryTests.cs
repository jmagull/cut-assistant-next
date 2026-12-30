using System.Collections.Concurrent;
using System.Text;
using CutAssistantNext.App.Services;
using CutAssistantNext.Core.Media;

namespace CutAssistantNext.App.Tests.Services;

public sealed class LocalCutlistDiscoveryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"can-local-{Guid.NewGuid():N}");
    private string Movie => Path.Combine(_root, "Original", "Aufnahme.HQ.mp4");
    private string Own => Path.Combine(_root, "Cutlists");
    private string Alongside => Movie + ".cutlist";
    private string Configured => Path.Combine(Own, "Aufnahme.HQ.mp4.cutlist");
    internal static CutlistMediaContext Context(string movie) => new(movie,
        new MediaAnalysisResult("mp4", null, 1234, TimeSpan.FromSeconds(100),
            [new VideoStreamInfo(0, "h264", null, 1920, 1080, null, null, 25, null)], []), 1);
    internal static byte[] Bytes(string comment = "bisherige Arbeit", string apply = "Aufnahme.HQ.mp4", string size = "1234", string fps = "25") =>
        Encoding.UTF8.GetBytes($"""
            [General]
            ApplyToFile={apply}
            OriginalFileSizeBytes={size}
            FramesPerSecond={fps}
            NoOfCuts=3
            [Cut0]
            Start=0
            Duration=10
            [Cut1]
            Start=20
            Duration=20
            [Cut2]
            Start=50
            Duration=50
            [Info]
            RatingByAuthor=4
            Author=Testautor
            UserComment={comment}
            """);

    public LocalCutlistDiscoveryTests()
    {
        Directory.CreateDirectory(Own);
        Directory.CreateDirectory(Path.GetDirectoryName(Movie)!);
    }
    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public async Task ReadsOnlyTwoExactPathsAndNeverSimilarNamesOrDirectories()
    {
        var reads = new ConcurrentBag<string>();
        var service = new LocalCutlistDiscoveryService((path, _) =>
        { reads.Add(path); return Task.FromResult<byte[]?>(Bytes()); });
        var result = await service.SearchAsync(Context(Movie), Own);
        Assert.Equal(new[] { Configured, Alongside }.Order(), reads.Order());
        var row = Assert.Single(result.Rows);
        Assert.Equal(2, row.Local!.Paths.Count);
        Assert.True(row.CanLoad);
        Assert.Equal("Plausibel passend", row.Finding);
        Assert.DoesNotContain("Unfertig", row.Details);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EitherAllowedDirectoryCanSupplyTheOnlyCandidate(bool own)
    {
        var path = own ? Configured : Alongside;
        await File.WriteAllBytesAsync(path, Bytes());
        var before = await File.ReadAllBytesAsync(path);
        var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own);
        Assert.Equal(path, Assert.Single(result.Rows).Local!.Paths.Single());
        Assert.Equal(before, await File.ReadAllBytesAsync(path));
    }

    [Fact]
    public void SameDirectoryWithDifferentCaseAndTrailingSeparatorIsProbedOnce()
    {
        var paths = LocalCutlistDiscoveryService.CandidatePaths(Movie, Path.GetDirectoryName(Movie)!.ToUpperInvariant() + "\\");
        Assert.Single(paths);
        Assert.EndsWith("Aufnahme.HQ.mp4.cutlist", paths[0]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("relative")]
    public void MissingOrRelativeConfigurationDoesNotAddAnotherSearchDirectory(string? configured) =>
        Assert.Equal(Alongside, Assert.Single(LocalCutlistDiscoveryService.CandidatePaths(Movie, configured)));

    [Theory]
    [InlineData(".HQ.mp4", ".HQ.avi", ".mpg.HQ.avi")]
    [InlineData(".HD.mp4", ".HD.avi", ".mpg.HD.avi")]
    public void BatchCandidatePathsRemainLimitedToPreviousSameQualityPaths(string current, string first, string second)
    {
        const string stem = "Film_26.12.27_23-40_srtl_95_TVOON_DE";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, stem + current);
        var names = LocalCutlistDiscoveryService.CandidatePaths(movie, Own).Select(Path.GetFileName).ToArray();
        Assert.Equal(new[] { stem + current + ".cutlist", stem + first + ".cutlist", stem + second + ".cutlist" },
            names.Take(3));
        Assert.Equal(names.Take(3), names.Skip(3));
    }

    [Fact]
    public async Task DifferentCommentsOfSameLengthRemainSeparateCandidates()
    {
        await File.WriteAllBytesAsync(Configured, Bytes("Arbeit A"));
        await File.WriteAllBytesAsync(Alongside, Bytes("Arbeit B"));
        var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own);
        Assert.Equal(2, result.Rows.Count);
        Assert.All(result.Rows, row => Assert.Single(row.Local!.Paths));
    }

    [Fact]
    public async Task ReadOnlyCutlistIsFoundAndNeverWritten()
    {
        await File.WriteAllBytesAsync(Configured, Bytes());
        File.SetAttributes(Configured, FileAttributes.ReadOnly);
        try
        {
            var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own);
            Assert.True(Assert.Single(result.Rows).CanLoad);
            Assert.Equal(Bytes(), await File.ReadAllBytesAsync(Configured));
        }
        finally { File.SetAttributes(Configured, FileAttributes.Normal); }
    }

    [Fact]
    public async Task BrokenFirstFileDoesNotHideValidSecondFile()
    {
        await File.WriteAllTextAsync(Configured, "[General]\nNoOfCuts=1");
        await File.WriteAllBytesAsync(Alongside, Bytes());
        var rows = (await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own)).Rows;
        Assert.Equal(2, rows.Count);
        Assert.Single(rows, row => row.CanLoad);
        Assert.Single(rows, row => row.Finding == "Nicht verarbeitbar");
    }

    [Fact]
    public async Task UnreachableOrSlowFirstPathDoesNotPreventSecondResult()
    {
        var service = new LocalCutlistDiscoveryService((path, _) => path == Configured
            ? new TaskCompletionSource<byte[]?>().Task : Task.FromResult<byte[]?>(Bytes()), TimeSpan.FromSeconds(1));
        var result = await service.SearchAsync(Context(Movie), Own);
        Assert.Equal(Alongside, Assert.Single(result.Rows).Local!.Paths.Single());
        Assert.True(result.HasIssue);
    }

    [Fact]
    public async Task InvalidDeclaredCutCountIsBoundedWithoutChangingManualParserRules()
    {
        await File.WriteAllTextAsync(Configured, "[General]\nNoOfCuts=2000000000\n[Info]\nRatingByAuthor=5");
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own)).Rows);
        Assert.False(row.CanLoad);
        Assert.Contains("zu viele", row.Details);
    }

    [Theory]
    [InlineData("", "", "", true, "Unklar")]
    [InlineData("AndererFilm.mp4", "1234", "25", false, "Widerspruch")]
    [InlineData("Aufnahme.HQ.mp4", "1234", "50", false, "Widerspruch")]
    [InlineData("Aufnahme.HQ.mp4", "3000", "25", true, "Unklar")]
    public async Task SeparatesMissingOrContradictoryIdentityFromDocumentValidity(string apply, string size, string fps,
        bool selectable, string finding)
    {
        await File.WriteAllBytesAsync(Configured, Bytes(apply: apply, size: size, fps: fps));
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own)).Rows);
        Assert.NotNull(row.Document);
        Assert.Equal(selectable, row.CanLoad);
        Assert.Equal(finding, row.Finding);
    }

    [Fact]
    public async Task OversizedFilesAreNotParsedAndOtherPathStillWorks()
    {
        using (var file = File.Create(Configured)) file.SetLength(LocalCutlistDiscoveryService.MaximumFileBytes + 1);
        await File.WriteAllBytesAsync(Alongside, Bytes());
        var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(Movie), Own);
        Assert.Single(result.Rows);
        Assert.True(result.HasIssue);
    }

    [Fact]
    public async Task ValidDocumentForLongerMediaIsAnIdentityConflictRatherThanCorrupt()
    {
        await File.WriteAllBytesAsync(Configured, Bytes());
        var context = Context(Movie);
        context = context with { Analysis = context.Analysis with { Duration = TimeSpan.FromSeconds(60) } };
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(context, Own)).Rows);
        Assert.NotNull(row.Document);
        Assert.Equal("Widerspruch", row.Finding);
        Assert.False(row.CanLoad);
        Assert.Contains("Videoende", row.Details);
    }

    [Theory]
    [InlineData("Titel_26.11.29_20-15_4plus_150_TVOON_DE.HQ.mp4", "25", true)]
    [InlineData("Titel_26.11.29_23-05_4plus_150_TVOON_DE.HQ.mp4", "25", false)]
    [InlineData("Titel_26.11.29_20-15_4plus_150_TVOON_DE.HQ.avi", "25", false)]
    [InlineData("Titel_26.11.29_20-15_4plus_150_TVOON_DE.HQ.mp4", "50", true)]
    [InlineData("Titel_26.11.29_20-15_4plus_150_TVOON_DE.HQ.mp4", "30", false)]
    [InlineData("", "25", false)]
    public async Task ConfiguredAlternativeRequiresItsOwnProvenanceAndCompatibleFrameRate(string apply, string fps, bool canLoad)
    {
        const string stem = "Titel_26.11.29_20-15_4plus_150_TVOON_DE";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, stem + ".HD.mp4");
        var alternative = Path.Combine(Own, stem + ".HQ.mp4.cutlist");
        await File.WriteAllBytesAsync(alternative, Bytes(apply: apply, fps: fps));

        var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(movie), Own);

        var row = Assert.Single(result.Rows);
        Assert.Equal(alternative, Assert.Single(row.Local!.Paths));
        Assert.Equal(canLoad, row.CanLoad);
        Assert.Equal(canLoad ? "Alternative: HQ" : "Widerspruch", row.Finding);
    }

    [Theory]
    [InlineData("1230331", "2338227")]
    [InlineData("2338227", "1230331")]
    [InlineData("7", "000123456789012345678901")]
    public async Task IndividualizedLocalSearchUsesSameBroadcastAndAllQualityRules(string currentId, string otherId)
    {
        const string stem = "The_Christmas_Chalet_user7_26.12.27_23-40_srtl_95_TVOON_AT";
        var current = stem + "_user" + currentId + ".HQk.mp4";
        var other = stem + "_user" + otherId + ".HQk.mp4";
        var quality = stem + "_user9.HD.mp4";
        var classic = stem + ".HQk.mp4";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, current);
        var nested = Directory.CreateDirectory(Path.Combine(Own, "nested"));
        var candidates = new[] { (Own, current), (Own, other), (Path.GetDirectoryName(Movie)!, other),
            (Own, quality), (Own, classic), (Own, other.Replace("23-40", "23-41")),
            (Own, other.Replace("TVOON_AT", "TVOON_DE")), (Own, other.Replace("srtl", "rtl")),
            (Own, stem + "_userABC.HQk.mp4"), (nested.FullName, stem + "_user456.HQk.mp4") };
        foreach (var (dir, name) in candidates)
            await File.WriteAllBytesAsync(Path.Combine(dir, name + ".cutlist"), Bytes(apply: name));
        var result = await new LocalCutlistDiscoveryService().SearchAsync(Context(movie), Own);
        Assert.False(result.HasIssue);
        Assert.Equal(4, result.Rows.Count);
        Assert.All(result.Rows, row => { Assert.True(row.CanLoad); Assert.Equal("Lokal", row.Source); });
        Assert.Equal(current + ".cutlist", Assert.Single(result.Rows, row => !row.IsAlternative).CutlistFileName);
        var template = Assert.Single(result.Rows, row => row.CutlistFileName == other + ".cutlist");
        Assert.Equal(2, template.Local!.Paths.Count);
        Assert.Equal(CutlistRecordingMatch.IndividualizedAlternative, template.RecordingMatch);
        Assert.Equal("MP4 HQk", template.DisplayFormat);
        Assert.StartsWith("Vorlage:", template.Finding);
        Assert.Contains("Zeitachse", template.Details);
        Assert.Single(result.Rows, row => row.IsAlternativeQuality);
        var imported = await CutlistSelectionReader.ReadAsync(template, movie, (_, _, _) => throw new InvalidOperationException());
        Assert.Equal(other, imported.Document.General.ApplyToFile);
        Assert.Null(imported.ServerSource);
        Assert.False(LocalCutlistImport.CanOverwriteSource(imported.LocalFilePath!, template.RecordingMatch, false,
            (true, null), "Testautor", "Testautor", Own));
        Assert.Equal(Bytes(apply: other), await File.ReadAllBytesAsync(imported.LocalFilePath!));
        Assert.All(LocalCutlistDiscoveryService.CandidatePaths(movie, Own), path => Assert.EndsWith(current + ".cutlist", path));
    }

    [Theory]
    [InlineData("_user9999.HQk.mp4")]
    [InlineData("_user1230331.HQk.mp4")]
    [InlineData("_user2338227.HD.mp4")]
    [InlineData("")]
    public async Task IndividualizedLocalCandidateMustNameItsOwnConcreteOriginal(string suffix)
    {
        const string stem = "Film_26.12.27_23-40_srtl_95_TVOON_CH";
        var current = stem + "_user1230331.HQk.mp4";
        var offered = stem + "_user2338227.HQk.mp4";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, current);
        var path = Path.Combine(Own, offered + ".cutlist");
        await File.WriteAllBytesAsync(path, Bytes(apply: suffix.Length == 0 ? "" : stem + suffix));
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(Context(movie), Own)).Rows);
        Assert.False(row.CanLoad);
        Assert.Equal("Widerspruch", row.Finding);
        await Assert.ThrowsAsync<InvalidOperationException>(() => CutlistSelectionReader.ReadAsync(row, movie,
            (_, _, _) => throw new InvalidOperationException()));
    }

    [Fact]
    public async Task IndividualizedLocalSelectionRejectsChangedBytesAndUnrelatedMedia()
    {
        const string stem = "Film_26.12.27_23-40_srtl_95_TVOON_DE";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, stem + "_user1230331.HQk.mp4");
        var other = stem + "_user2338227.HQk.mp4";
        var path = Path.Combine(Own, other + ".cutlist");
        await File.WriteAllBytesAsync(path, Bytes(apply: other));
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(Context(movie), Own)).Rows);
        Assert.True(row.CanLoad);
        await Assert.ThrowsAsync<InvalidDataException>(() => CutlistSelectionReader.ReadAsync(row, movie.Replace("23-40", "23-41"),
            (_, _, _) => throw new InvalidOperationException()));
        await File.WriteAllBytesAsync(path, Bytes("changed", apply: other));
        await Assert.ThrowsAsync<IOException>(() => CutlistSelectionReader.ReadAsync(row, movie,
            (_, _, _) => throw new InvalidOperationException()));
    }

    [Fact]
    public async Task ClassicOtrWithUserInTitleDoesNotDiscoverIndividualizedTemplates()
    {
        const string stem = "Film_user123_26.12.27_23-40_srtl_95_TVOON_DE";
        var current = stem + ".HQ.mp4";
        var other = stem + "_user999.HQ.mp4";
        var movie = Path.Combine(Path.GetDirectoryName(Movie)!, current);
        await File.WriteAllBytesAsync(Path.Combine(Own, current + ".cutlist"), Bytes(apply: current));
        await File.WriteAllBytesAsync(Path.Combine(Own, other + ".cutlist"), Bytes(apply: other));
        var row = Assert.Single((await new LocalCutlistDiscoveryService().SearchAsync(Context(movie), Own)).Rows);
        Assert.Equal(current + ".cutlist", row.CutlistFileName);
        Assert.False(row.IsAlternative);
    }
}

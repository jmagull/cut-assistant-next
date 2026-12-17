using System.Text;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Serialization;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistFrameRateConversionTests
{
    private const string Stem = "High_Potential__Elf_Minuten_S02E03_26.12.07_20-10_sf2_50_TVOON_DE";

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task OriginalReferenceTimesMappedInTheTargetMode(bool toHd, bool keepMode)
    {
        var source = Stem + (toHd ? ".HQ.mp4" : ".HD.mp4");
        var target = Stem + (toHd ? ".HD.mp4" : ".HQ.mp4");
        var rate = toHd ? 50 : 25;
        var sourceRate = toHd ? 25 : 50;
        var start = toHd ? "747.32" : "746.54";
        var length = toHd ? "2436.3999999" : "2441.28";
        var fixtureDirectory = Environment.GetEnvironmentVariable("CAN_CUTLIST_FPS_REFERENCE");
        var bytes = fixtureDirectory is null
            ? Encoding.UTF8.GetBytes(Content(source, sourceRate, start, length))
            : await File.ReadAllBytesAsync(Path.Combine(fixtureDirectory, source + ".cutlist"));
        var result = CutlistResultRow.FromServer(new() { Id = "2083300", CutlistFileName = source + ".cutlist" },
            "https://example.test/", CutlistRecordingMatch.AlternativeQuality);
        var selected = await CutlistSelectionReader.ReadAsync(result, target, (_, _, _) => Task.FromResult(bytes));
        var input = selected.Document;
        var media = Media(rate) with { FileSizeBytes = toHd ? 1116771040 : 535602941 };
        Assert.True(CutlistFrameRateConversion.IsMismatch(input.General.FramesPerSecond, rate));
        Assert.True(CutlistFrameRateConversion.CanConvert(input, media, CutlistRecordingIdentity.Compare(target, source)));
        Assert.False(CutlistFrameRateConversion.CanConvert(input, media, CutlistRecordingMatch.Different));
        var original = Assert.Single(input.Cuts);
        var nativePath = fixtureDirectory is null ? null : Path.Combine(fixtureDirectory, target);
        var ffprobe = Environment.GetEnvironmentVariable("CAN_CUTLIST_FPS_FFPROBE");
        IFrameAnalysisRunner runner = toHd && nativePath is not null && File.Exists(nativePath) && ffprobe is not null
            ? new FfprobeFrameRunner(ffprobe) : new Grid(rate);
        var mapped = await CutlistFrameRateConversion.ConvertAsync(input, nativePath ?? target, media,
            media.Duration!.Value, runner, default);
        var converted = Assert.Single(mapped.Cuts);
        Assert.Equal(toHd ? 747.32 : 746.52, converted.Start.TotalSeconds, 6);
        Assert.Equal(toHd ? 3183.72 : 3187.8, converted.End.TotalSeconds, 6);
        Assert.Equal(toHd ? 747.32 : 746.54, original.Start.TotalSeconds, 6);
        Assert.Equal(toHd ? 2436.3999999 : 2441.28, original.Duration.TotalSeconds, 7);
        Assert.Equal(sourceRate, input.General.FramesPerSecond);

        var plan = CutlistImportReview.Analyze(mapped, media.Duration.Value, media).Plan;
        var editor = new CutPlanViewModel();
        editor.Initialize(plan.MediaDuration, keepMode ? CutEditingMode.Keep : CutEditingMode.Remove);
        editor.LoadCutPlan(plan);
        var kept = Assert.Single(CutlistKeepSegmentBuilder.Build(editor.CreateCutPlanSnapshot()));
        Assert.Equal(converted.Start, kept.Start);
        Assert.Equal(converted.End, kept.End);

        var generation = CutlistGenerationViewModelFactory.Create(new(), new() { DefaultNameTemplate = "%Name%" }, target, media);
        generation.SelectedRating = 5;
        var saved = generation.CreateDocument(editor.CreateCutPlanSnapshot(), target, "2.0.0", media);
        Assert.Equal(rate, saved.General.FramesPerSecond);
        Assert.Equal(target, saved.General.ApplyToFile);
        Assert.Equal(media.FileSizeBytes, saved.General.OriginalFileSizeBytes);
        Assert.Equal(source, input.General.ApplyToFile);
    }

    [Fact]
    public async Task LocalSearchAllowsTheSameAlternativeAndStillRejectsAnotherBroadcast()
    {
        var target = Path.GetFullPath(Stem + ".HD.mp4");
        var source = Stem + ".HQ.mp4";
        var media = Media(50);
        var result = await new LocalCutlistDiscoveryService((path, _) =>
            Task.FromResult(path.EndsWith(source + ".cutlist", StringComparison.Ordinal)
                ? Encoding.UTF8.GetBytes(Content(source, 25, "747.32", "2436.3999999")) : null))
            .SearchAsync(new CutlistMediaContext(target, media, 1), null, includeOtherQualities: true);
        Assert.True(Assert.Single(result.Rows).CanLoad);

        var foreignName = source.Replace("20-10", "20-11");
        result = await new LocalCutlistDiscoveryService((path, _) =>
            Task.FromResult(path.EndsWith(source + ".cutlist", StringComparison.Ordinal)
                ? Encoding.UTF8.GetBytes(Content(foreignName, 25, "747.32", "2436.3999999")) : null))
            .SearchAsync(new CutlistMediaContext(target, media, 1), null, includeOtherQualities: true);
        Assert.DoesNotContain(result.Rows, row => row.CanLoad);
    }

    [Theory]
    [InlineData("4", "5", true)]
    [InlineData("3", "5", false)]
    [InlineData("4", "4", false)]
    public void MixedFrameAndTimeFieldsMustAgree(string start, string duration, bool valid)
    {
        var content = Content(Stem + ".HQ.mp4", 25, "0.16", "0.2", $"StartFrame={start}\nDurationFrames={duration}");
        if (valid) Assert.Single(CutlistParser.Parse(content).Cuts);
        else Assert.Throws<FormatException>(() => CutlistParser.Parse(content));
    }

    [Theory]
    [InlineData("0.999", "0.001", false)]
    [InlineData("0.9", "0.109", true)]
    [InlineData("0.9", "0.12", false)]
    public async Task ExclusiveEndUsesLastFrameDurationAndCollapsedOrOverlongRangesAreRejected(string start, string length, bool valid)
    {
        var media = Media(50);
        var doc = CutlistParser.Parse(Content(Stem + ".HQ.mp4", 25, start, length));
        var end = TimeSpan.FromSeconds(1);
        var conversion = CutlistFrameRateConversion.ConvertAsync(doc, "target", media, end, new Grid(50, last: 0.98), default);
        if (valid) Assert.Equal(end, Assert.Single((await conversion).Cuts).End);
        else await Assert.ThrowsAsync<InvalidDataException>(() => conversion);
    }

    [Fact]
    public async Task UsesActualTargetPtsAndContainerOriginInsteadOfAnIdealFpsGrid()
    {
        var media = Media(50) with { StartTimeSeconds = 2 };
        var doc = CutlistParser.Parse(Content(Stem + ".HQ.mp4", 25, "1.004", "0.102"));
        var result = await CutlistFrameRateConversion.ConvertAsync(doc, "target", media, media.Duration!.Value,
            new Grid(50, origin: 2, offset: 0.006), default);
        var cut = Assert.Single(result.Cuts);
        Assert.Equal(1.006, cut.Start.TotalSeconds, 6);
        Assert.Equal(1.106, cut.End.TotalSeconds, 6);
    }

    private static MediaAnalysisResult Media(int fps) => new("mp4", null, 1116771040, TimeSpan.FromSeconds(4498.58),
        [new(0, "h264", null, null, null, null, null, fps, null)], []) { StartTimeSeconds = 0 };

    private static string Content(string name, int fps, string start, string length, string extra = "") => $"""
        [General]
        ApplyToFile={name}
        FramesPerSecond={fps}
        NoOfCuts=1
        [Cut0]
        Start={start}
        Duration={length}
        {extra}
        [Info]
        RatingByAuthor=5
        """;

    private sealed class Grid(int fps, double origin = 0, double offset = 0, double last = double.PositiveInfinity) : IFrameAnalysisRunner
    {
        public Task<VideoFrameWindow> RunAsync(string path, int stream, TimeSpan start, TimeSpan end,
            CancellationToken cancellationToken = default)
        {
            var first = Math.Max(0, (int)Math.Floor((start.TotalSeconds - origin) * fps));
            var final = (int)Math.Floor(Math.Min(end.TotalSeconds - origin, last) * fps + 0.00001);
            var frames = Enumerable.Range(first, Math.Max(0, final - first + 1)).Select((n, i) =>
                new VideoFrameInfo(i, (long)Math.Round((n / (double)fps + origin + offset) * 1000),
                    null, null, 1000 / fps, null, null)).ToArray();
            return Task.FromResult(new VideoFrameWindow(stream, new(1, 1000), (decimal)origin, (decimal)origin, frames));
        }
    }
}

using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;

namespace CutAssistantNext.App.Tests;

public sealed class CutEngineRecommendationTests
{
    [Theory]
    [InlineData(1.0, true, true, true, "Empfehlung: MP4Box", false, false)]
    [InlineData(1.04, true, true, true, "Framegenaue Alternativen", true, true)]
    [InlineData(1.04, true, true, false, "Framegenaue Empfehlung", true, false)]
    [InlineData(1.04, true, false, true, "Framegenaue Empfehlung", false, true)]
    [InlineData(1.0, false, true, true, "Keine eindeutige", false, false)]
    [InlineData(1.04, true, false, false, "Keine eindeutige", false, false)]
    [InlineData(1.0, true, false, true, "Empfehlung: MP4Box", false, false, "eac3")]
    [InlineData(1.04, true, true, true, "Framegenaue Alternativen", true, true, "eac3")]
    [InlineData(1.04, true, false, true, "Framegenaue Empfehlung", false, true, "eac3")]
    [InlineData(1.04, true, true, false, "Framegenaue Empfehlung", true, false, "eac3")]
    [InlineData(1.04, true, false, false, "Keine eindeutige", false, false, "eac3")]
    [InlineData(1.04, true, false, true, "Framegenaue Empfehlung", false, true, "eac3", true)]
    [InlineData(1.04, true, true, true, "Keine eindeutige", false, false, "pcm_s16le")]
    public void RecommendsOnlyAvailableMotorSuitedToBoundaries(double start, bool mp4, bool otr, bool light,
        string expected, bool recommendsOtr, bool recommendsLight, string codec = "ac3", bool singleTrack = false)
    {
        var duration = TimeSpan.FromSeconds(3);
        var plan = new CutPlan(duration);
        plan.Add(new RemoveSegment(TimeSpan.FromSeconds(start), TimeSpan.FromSeconds(2)));
        var media = new MediaAnalysisResult("mov,mp4", null, null, duration,
            [new(0, "h264", null, null, null, null, null, 25, null)],
            singleTrack ? [new(1, codec, null, 48000, 2, null)] :
                [new(1, "aac", null, 48000, 2, null), new(2, codec, null, 48000, 2, null)]);
        var window = new VideoFrameWindow(0, new(1, 25), 0, 0,
            [new(0, 0, null, null, null, true, "I"), new(0, 25, null, null, null, true, "I"), new(0, 50, null, null, null, true, "I")]);
        var keyframes = VideoKeyframeIndex.Create(window, 0, duration, 0);

        var recommendation = CutEngineRecommendation.Evaluate(media, plan, keyframes, mp4, otr, light);
        Assert.StartsWith(expected, recommendation);
        if (!expected.StartsWith("Keine", StringComparison.Ordinal))
        {
            var audioText = codec == "ac3" ? "2 AAC-/AC-3-Tonspuren erkannt." : singleTrack
                ? "Eine E-AC-3-Tonspur erkannt." : "2 Tonspuren erkannt, darunter E-AC-3.";
            Assert.Contains(Environment.NewLine + audioText, recommendation);
        }
        Assert.Equal(codec == "eac3" && recommendsOtr,
            recommendation.Contains("E-AC-3 je nach Schnittgrenze", StringComparison.Ordinal));
        Assert.Equal(recommendsOtr, recommendation.Contains("otr-can – framegenau, Ton neu kodieren", StringComparison.Ordinal));
        Assert.Equal(recommendsLight, recommendation.Contains("otr-can Light – framegenau, Ton kopieren", StringComparison.Ordinal));
        Assert.StartsWith("Keine eindeutige", CutEngineRecommendation.Evaluate(media, plan, null, mp4, otr, light));
        Assert.StartsWith("Keine eindeutige", CutEngineRecommendation.Evaluate(media with { FormatName = "avi" }, plan, keyframes, mp4, otr, light));
    }
}

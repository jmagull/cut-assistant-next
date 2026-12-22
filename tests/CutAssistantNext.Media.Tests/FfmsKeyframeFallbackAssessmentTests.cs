using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.Media.Tests;

public sealed class FfmsKeyframeFallbackAssessmentTests
{
    private const int Count = 1500;
    private const string Keys = "# keyframe format v1\nfps 0\n0\n255\n505\n755\n1005\n1255\n";
    private static string Times(int count = Count, int step = 20, bool ambiguous = true) =>
        "# timecode format v2\n" + string.Join("\n", Enumerable.Range(0, count).Select(i =>
            (i + (ambiguous ? i == 0 ? 1 : i >= 250 && i < 256 ? 3 : 2 : 0)) * step)) + "\n";

    [Theory]
    [InlineData(20, 50)]
    [InlineData(40, 25)]
    public async Task OnlyAlternativeQualifiesAfterStrictTypedRejection(int step, int fps)
    {
        var times = Times(step: step);
        var strict = await Assert.ThrowsAsync<InvalidDataException>(() =>
            FfmsTimecodeValidator.ValidateForOtrCanAsync(new StringReader(times)));
        var cause = Assert.IsType<FfmsAmbiguousTimecodeException>(strict.InnerException);
        Assert.Equal(257, cause.Frame);
        Assert.Equal(258, cause.Line);
        Assert.Equal(cause.PreviousMicroseconds, cause.CurrentMicroseconds);
        await FfmsKeyframeFallbackAssessment.AssessAsync(new StringReader(times), new StringReader(Keys), Count,
            fps, TimeSpan.FromMilliseconds((Count + 2) * step),
            [new(TimeSpan.FromMilliseconds(500 * step), TimeSpan.FromMilliseconds(250 * step))]);
    }

    [Theory]
    [InlineData("truncated")]
    [InlineData("invalid-later")]
    [InlineData("large-jump")]
    [InlineData("bad-keys")]
    [InlineData("no-key-in-range")]
    [InlineData("tail")]
    [InlineData("valid")]
    [InlineData("wrong-fps")]
    [InlineData("wrong-duration")]
    public async Task RejectsUnsafeOrUnclassifiedIndexes(string test)
    {
        var times = test switch
        {
            "truncated" => Times(Count - 1),
            "invalid-later" => Times().Replace("20040\n", "NaN\n"),
            "large-jump" => Times().Replace("20040\n", "23000\n"),
            "valid" => Times(ambiguous: false),
            _ => Times()
        };
        var keys = test == "bad-keys" ? Keys.Replace("755\n", "505\n") : Keys;
        var keep = test switch
        {
            "no-key-in-range" => new KeepSegment(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)),
            "tail" => new KeepSegment(TimeSpan.FromSeconds(28), TimeSpan.FromSeconds(1)),
            _ => new KeepSegment(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(5))
        };
        await Assert.ThrowsAsync<InvalidDataException>(() => FfmsKeyframeFallbackAssessment.AssessAsync(
            new StringReader(times), new StringReader(keys), Count, test == "wrong-fps" ? 30 : 50,
            TimeSpan.FromSeconds(test == "wrong-duration" ? 35 : 30.04), [keep]));
    }

    [Fact]
    public async Task InvalidIndexIsNotTypedAsAmbiguous()
    {
        var error = await Assert.ThrowsAsync<InvalidDataException>(() =>
            FfmsTimecodeValidator.ValidateForOtrCanAsync(new StringReader("# timecode format v2\n0\nNaN\n")));
        Assert.Null(error.InnerException);
    }
}

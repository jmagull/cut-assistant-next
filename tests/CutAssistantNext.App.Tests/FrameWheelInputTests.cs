using CutAssistantNext.App.Services;

namespace CutAssistantNext.App.Tests;

public sealed class FrameWheelInputTests
{
    [Fact]
    public void AccumulatesPartialDeltasAndPreservesOrdinaryMultipleDetents()
    {
        var input = new FrameWheelInput();
        input.Add(40);
        Assert.False(input.TryTake(out _));
        input.Add(320);
        for (var step = 0; step < 3; step++)
        {
            Assert.True(input.TryTake(out var direction));
            Assert.Equal(1, direction);
        }
        Assert.False(input.TryTake(out _));
        input.Add(-120);
        Assert.True(input.TryTake(out var backward));
        Assert.Equal(-1, backward);
        Assert.False(input.TryTake(out _));
    }

    [Fact]
    public void CapsBacklogAndReversingDropsThePendingOldDirection()
    {
        var input = new FrameWheelInput();
        input.Add(12000);
        for (var step = 0; step < 4; step++) Assert.True(input.TryTake(out _));
        Assert.False(input.TryTake(out _));
        input.Add(360);
        input.Add(-60);
        Assert.False(input.TryTake(out _));
        input.Add(-60);
        Assert.True(input.TryTake(out var direction));
        Assert.Equal(-1, direction);
        input.Clear();
        Assert.False(input.TryTake(out _));
    }
}

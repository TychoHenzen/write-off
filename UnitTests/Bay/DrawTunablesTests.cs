using WriteOff.Core.Bay;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>The jaws reach out for 2 s, then draw the wreck in over 4 s.</summary>
public sealed class DrawTunablesTests
{
    private static readonly DrawTunables Draw = new() { ReachSeconds = 2, PullSeconds = 4 };

    [Fact]
    [Trait("Example", "E10")]
    public static void At_JustReleased_NothingReachedAndTheWreckHasNotMoved()
    {
        var step = Draw.At(0);

        Assert.Equal(0, step.Reach);
        Assert.Equal(0, step.Pull);
        Assert.False(step.Done);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void At_HalfwayThroughTheReach_BeamsHalfOutAndTheWreckStillInTheZone()
    {
        var step = Draw.At(1);

        Assert.Equal(0.5f, step.Reach);
        Assert.Equal(0, step.Pull);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void At_TheBeamsHaveLocked_FullyReachedAndTheDrawStarts()
    {
        var step = Draw.At(2);

        Assert.Equal(1, step.Reach);
        Assert.Equal(0, step.Pull);
    }

    // The pull eases in and out: halfway through its time it has covered half the way.
    [Fact]
    [Trait("Example", "E10")]
    public static void At_HalfwayThroughThePull_HalfwayToTheBerth()
    {
        var step = Draw.At(4);

        Assert.Equal(1, step.Reach);
        Assert.Equal(0.5f, step.Pull, 1e-4f);
    }

    [Fact]
    public static void At_AQuarterThroughThePull_LessThanAQuarterOfTheWay() =>
        Assert.InRange(Draw.At(3).Pull, 0.1f, 0.2f);

    [Theory]
    [InlineData(6)]
    [InlineData(60)]
    public static void At_AllTheTimeHasPassed_TheWreckIsInTheBerth(float seconds)
    {
        var step = Draw.At(seconds);

        Assert.Equal(1, step.Pull);
        Assert.True(step.Done);
    }

    [Fact]
    public static void Problems_Valid_None() => Assert.Empty(Draw.Problems("draw"));

    [Fact]
    public static void Problems_NoTimeToReachOrToPull_NamesEach()
    {
        var instant = new DrawTunables { ReachSeconds = 0, PullSeconds = -1 };

        Assert.Equal(
            ["draw.reach_seconds must be above 0, was 0", "draw.pull_seconds must be above 0, was -1"],
            instant.Problems("draw"));
    }
}

using WriteOff.Core.Grappling;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

public sealed class GrappleTunablesTests
{
    private static readonly GrappleTunables Set = ToolNumbers.Grapple;

    [Fact]
    public static void Problems_TestShape_None() => Assert.Empty(Set.Problems());

    [Fact]
    public static void MaxMass_FullPullOverTheSlowestSpeedUp() => Assert.Equal(500, Set.MaxMass, 6);

    [Fact]
    public static void Problems_MinLengthAsLongAsTheRange_SaysSo() =>
        Assert.Equal(["min_length must be shorter than range"], (Set with { MinLength = 15 }).Problems());

    [Fact]
    public static void Problems_EveryNumberZero_NamesEachOne()
    {
        var broken = new GrappleTunables
        {
            Range = 0,
            MinLength = 0,
            ReelStep = 0,
            MaxPull = 0,
            MinAcceleration = 0,
            Frequency = 0,
            DampingRatio = 0,
            ThrowSpeed = 0,
            ThrowImpulse = 0,
            TearSeconds = 0,
            TearCondition = 0,
        };

        Assert.Equal(
            [
                "range must be above 0, was 0", "min_length must be above 0, was 0",
                "min_length must be shorter than range", "reel_step must be above 0, was 0",
                "max_pull must be above 0, was 0", "min_acceleration must be above 0, was 0",
                "frequency must be above 0, was 0", "damping_ratio must be above 0, was 0",
                "throw_speed must be above 0, was 0", "throw_impulse must be above 0, was 0",
                "tear_seconds must be above 0, was 0", "tear_condition must be above 0, was 0",
            ],
            broken.Problems());
    }
}

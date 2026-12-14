using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>The corridor is checked with the layout that holds it.</summary>
public sealed class ApproachCorridorTests
{
    private static IEnumerable<string> Named(ApproachCorridor corridor) =>
        (BayLayouts.Small with { Approach = corridor }).Problems().Select(problem => problem.Split(' ')[0]);

    [Fact]
    public static void Problems_EveryValueZero_NamesEach()
    {
        var corridor = new ApproachCorridor { Direction = Vector3.Zero, Start = 0, Spacing = 0, Pairs = 0, Width = 0 };

        var names = Named(corridor);

        Assert.Equal(
            ["approach.direction", "approach.start", "approach.spacing", "approach.pairs", "approach.width"],
            names);
    }

    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(0, -2, 0)]
    public static void Problems_StraightUpOrDown_NamesTheDirection(float x, float y, float z) =>
        Assert.Equal(["approach.direction"], Named(BayLayouts.Small.Approach with { Direction = new(x, y, z) }));

    [Fact]
    public static void Problems_SlopedAlongTheRing_None() =>
        Assert.Empty(Named(BayLayouts.Small.Approach with { Direction = new(1, 0.07f, -1) }));
}

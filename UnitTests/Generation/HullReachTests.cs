using WriteOff.Core.Generation.Hull;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>How far out the skin reaches along a run: it slopes over the narrower module and never steps.</summary>
public sealed class HullReachTests
{
    // A metre of change takes two metres of ship.
    private const float Run = 2;

    [Fact]
    [Trait("Example", "E9")]
    public static void At_AModuleNarrowerThanTheOneBehindIt_SlopesDownOverItself()
    {
        var reach = new Reach([new(0, 10, 5), new(10, 20, 2)], Run);

        Assert.Equal(5, reach.At(10), 0.001f);
        Assert.Equal(3.5f, reach.At(13), 0.001f);
        Assert.Equal(2, reach.At(16), 0.001f);
        Assert.Equal(5, reach.At(5), 0.001f);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void At_AModuleNarrowerThanTheOneAheadOfIt_SlopesUpOverItself()
    {
        var reach = new Reach([new(0, 10, 2), new(10, 20, 5)], Run);

        Assert.Equal(2, reach.At(4), 0.001f);
        Assert.Equal(3.5f, reach.At(7), 0.001f);
        Assert.Equal(5, reach.At(10), 0.001f);
        Assert.Equal(5, reach.At(15), 0.001f);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void At_ANarrowModuleBetweenWiderOnes_IsFilledAndNeverPinches()
    {
        var reach = new Reach([new(0, 5, 5), new(5, 10, 2), new(10, 15, 4)], Run);

        Assert.All(Enumerable.Range(0, 151).Select(step => step / 10f), z => Assert.True(reach.At(z) >= 4 - 0.001f));
    }

    [Fact]
    public static void At_ABumpOnANarrowModule_StillHoldsTheModule()
    {
        var reach = new Reach([new(0, 4, 2), new(4, 5, 6), new(5, 20, 2)], Run);

        Assert.Equal(6, reach.At(4.5f), 0.001f);
        Assert.True(reach.At(0) >= 2);
        Assert.True(reach.At(20) >= 2);
    }

    [Fact]
    public static void Breaks_OfASlope_AreTheRunsEndsAndWhereTheSlopeStartsAndEnds()
    {
        var reach = new Reach([new(0, 10, 5), new(10, 40, 2)], Run);

        var breaks = reach.Breaks().Select(z => MathF.Round(z, 2)).Distinct().Order().ToList();

        Assert.Equal([0f, 10f, 16f, 40f], breaks);
    }

    [Fact]
    public static void Breaks_OfAFlatReach_AreOnlyTheRunsEnds() =>
        Assert.Equal([0f, 20f], new Reach([new(0, 10, 3), new(10, 20, 3)], Run).Breaks().Order());

    [Fact]
    [Trait("Example", "E9")]
    public static void At_ASlabSkin_TakesFiveMetresToChangeEvenASmallStep()
    {
        var skin = Hauled.Tunables.Makers.HalvorsenYards.Skin;
        var reach = new Reach([new(0, 10, 4.5f), new(10, 20, 3.9f)], skin);

        Assert.Equal(4.5f, reach.At(10), 0.001f);
        Assert.Equal(3.9f, reach.At(15), 0.001f);
        Assert.True(reach.At(12) > 4.1f);
    }
}

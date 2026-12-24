using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Generation.Hull;
using WriteOff.UnitTests.Support;
using Xunit;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Generation;

/// <summary>The faces and rings the skin is lofted from.</summary>
public sealed class HullGeometryTests
{
    private static readonly SkinRing Square = new(0, new Vector2(0, 1), [new(-1, 0), new(1, 0), new(1, 2), new(-1, 2)]);

    private static readonly SkinRing Wedge = new(0, new Vector2(0, 0), [new(0, -1), new(2, 1), new(-2, 1)]);

    [Fact]
    [Trait("Example", "E9")]
    public static void Of_ACrewedModule_ReachesOutToItsStarboardAirlock()
    {
        var plan = HullPlan.Of(Hauled.Ship(1), Hauled.Tunables);
        var (bridge, cargo) = (Cross.Of(plan.Rooms[0], plan), Cross.Of(plan.Rooms[2], plan));

        Assert.Equal(Hauled.Tunables.Airlock.Depth, bridge.Left + bridge.Right, 0.001f);
        Assert.Equal(0, cargo.Left + cargo.Right, 0.001f);
    }

    [Fact]
    public static void Max_TwoFaces_HoldsBothSidesAndTheHigherTop()
    {
        var (first, second) = (new Cross(1, 2, 5, -3), new Cross(-1, 4, 3, -3));

        var both = first.Max(second);

        Assert.Equal((-5, 3, 5), (both.Left, both.Right, both.Top));
    }

    [Fact]
    public static void FloorEdge_OfARing_IsTheEdgeItsBottomLiesOnAtThatPlace()
    {
        Assert.Equal(0, Square.FloorEdge(0.5f));
        Assert.Equal(0, Wedge.FloorEdge(1));
        Assert.Equal(2, Wedge.FloorEdge(-1));
    }

    [Fact]
    public static void HeightOn_AnEdge_IsItsHeightAtThatPlace()
    {
        Assert.Equal(0, Wedge.HeightOn(0, 1), 0.001f);
        Assert.Equal(0, Square.HeightOn(1, 1), 0.001f);
        Assert.Equal(0, Square.HeightOn(0, 0.5f), 0.001f);
    }

    [Fact]
    public static void Reach_OfARing_IsHowFarItsFarthestSideStandsFromItsCentre()
    {
        Assert.Equal(1, Square.Reach, 0.001f);
        Assert.Equal(2, Wedge.Reach, 0.001f);
    }

    [Fact]
    public static void Between_TwoRings_GivesThePlaceAlongTheWay()
    {
        var far = Square.At(10);

        var half = Square.Between(far, 0.5f);

        Assert.Equal(5, half.Z);
        Assert.Equal(Square.Ring, half.Ring);
    }
}

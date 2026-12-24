using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class PolygonPrismTests
{
    private static readonly Vector3[] Floor = [new(0, 0, 0), new(4, 0, 0), new(4, 0, -2), new(0, 0, -2)];

    [Fact]
    public static void Of_CornersCounterClockwiseSeenFromAbove_FaceUp()
    {
        var prism = PolygonPrism.Of(Floor, 0.1f);

        AssertVector.Near(Vector3.UnitY, prism.Normal);
        Assert.Equal(8, prism.Outline.Area, 1e-4);
        Assert.Equal(0.1f, prism.Thickness);
    }

    [Fact]
    public static void Of_CornersClockwiseSeenFromAbove_FaceDown()
    {
        var prism = PolygonPrism.Of([.. Floor.Reverse()], 0.1f);

        AssertVector.Near(-Vector3.UnitY, prism.Normal);
    }

    [Fact]
    public static void Of_AFace_SitsCenteredOnItsCorners()
    {
        var prism = PolygonPrism.Of(Floor, 0.2f);

        AssertVector.Near(new Vector3(2, 0, -1), prism.Origin);
        AssertVector.Near(new Vector3(2, 0, -1), prism.Centroid);
    }

    [Fact]
    public static void Of_ASlantedFace_ReachesItsCornersAndIsThickAcrossTheSlant()
    {
        Vector3[] slope = [new(0, 0, 0), new(2, 0, 0), new(2, 1, -1), new(0, 1, -1)];

        var prism = PolygonPrism.Of(slope, 0.1f);

        Assert.Equal(2 * MathF.Sqrt(2), (float)prism.Outline.Area, 1e-4f);
        Assert.All(slope, corner => Assert.True(prism.DistanceTo(corner) < 1e-4f));
        Assert.True(prism.Bounds().Size.Y > 1);
    }

    [Fact]
    public static void Of_CornersThatLieNearlyFlat_ProjectOntoTheirAveragePlane()
    {
        Vector3[] warped = [new(0, 0, 0), new(4, 0, 0), new(4, 0.02f, -2), new(0, 0, -2)];

        var prism = PolygonPrism.Of(warped, 0.1f);

        Assert.All(warped, corner => Assert.True(prism.DistanceTo(corner) < 0.02f));
    }

    [Fact]
    public static void Of_CornersInALine_Throws() =>
        Assert.Throws<ArgumentException>(() => PolygonPrism.Of([new(0, 0, 0), new(1, 0, 0), new(2, 0, 0)], 0.1f));
}

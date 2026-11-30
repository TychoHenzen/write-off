using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>A 4 by 2 rectangle and a 2 by 2 square, both centered on the origin, cut along straight lines.</summary>
public sealed class OutlineClippingTests
{
    private static readonly ConvexOutline Wide = ConvexOutline.Rectangle(new Vector2(4, 2));

    private static readonly ConvexOutline Square = ConvexOutline.Rectangle(new Vector2(2, 2));

    private static readonly Vector2 Diagonal = Vector2.Normalize(new Vector2(1, -1));

    [Fact]
    public static void Keep_LineThroughTheMiddle_TheHalfInside()
    {
        var right = OutlineClipping.Keep(Wide, new HalfPlane(Vector2.UnitX, 0))!;

        Assert.Equal([new(0, -1), new(2, -1), new(2, 1), new(0, 1)], right.Corners);
        Assert.Equal(4, right.Area, 6);
    }

    [Fact]
    public static void Keep_LineBeyondTheOutline_NullOnTheFarSide() =>
        Assert.Null(OutlineClipping.Keep(Wide, new HalfPlane(Vector2.UnitX, -3)));

    [Fact]
    public static void Keep_LineBeyondTheOutline_WholeOnTheNearSide() =>
        Assert.Equal(Wide.Corners, OutlineClipping.Keep(Wide, new HalfPlane(Vector2.UnitX, 3))!.Corners);

    [Fact]
    public static void Keep_LineAlongAnEdge_NullOutside() =>
        Assert.Null(OutlineClipping.Keep(Wide, new HalfPlane(Vector2.UnitX, -2)));

    [Fact]
    public static void Keep_LineThroughTwoCorners_TriangleWithNoNewCorner()
    {
        var below = OutlineClipping.Keep(Square, new HalfPlane(Diagonal, 0))!;

        Assert.Equal([new(-1, -1), new(1, -1), new(1, 1)], below.Corners);
        Assert.Equal(2, below.Area, 6);
    }

    [Fact]
    public static void Keep_CornersJustOffTheLine_CountAsOnIt() =>
        Assert.Equal(3, OutlineClipping.Keep(Square, new HalfPlane(Diagonal, 3e-6f))!.Corners.Count);

    // The line runs from the corner at (-1, -1) to the middle of the top edge, (0, 1).
    [Fact]
    public static void Keep_LineThroughOneCorner_CutsTheFarEdgeOnBothSides()
    {
        var line = new HalfPlane(Vector2.Normalize(new Vector2(2, -1)), 1 / MathF.Sqrt(5));

        var right = OutlineClipping.Keep(Square, line)!;
        var left = OutlineClipping.Keep(Square, line.Opposite)!;

        Assert.Equal(3, right.Area, 5);
        Assert.Equal([new(-1, -1), new(0, 1), new(-1, 1)], left.Corners.Select(Rounded));
    }

    private static Vector2 Rounded(Vector2 corner) => new(MathF.Round(corner.X, 4), MathF.Round(corner.Y, 4));
}

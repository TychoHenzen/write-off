using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class ConvexOutlineTests
{
    private static readonly ConvexOutline Wide = ConvexOutline.Rectangle(new Vector2(4, 2));

    [Fact]
    public static void Rectangle_Size_CenteredWithWidthTimesHeightArea()
    {
        Assert.Equal(8, Wide.Area, 6);
        Assert.Equal(Vector2.Zero, Wide.Centroid);
    }

    [Fact]
    public static void Constructor_RightTriangle_AreaAndCentroidFromItsCorners()
    {
        var triangle = new ConvexOutline([Vector2.Zero, new(3, 0), new(0, 3)]);

        Assert.Equal(4.5, triangle.Area, 6);
        Assert.True(Vector2.Distance(new Vector2(1, 1), triangle.Centroid) < 1e-5f);
    }

    [Fact]
    public static void Perimeter_Rectangle_SumOfItsSides() => Assert.Equal(12, Wide.Perimeter, 5);

    public static TheoryData<Vector2[]> NotConvexCounterClockwise { get; } = new()
    {
        new Vector2[] { Vector2.Zero, Vector2.UnitX },
        new Vector2[] { Vector2.Zero, new(0, 3), new(3, 0) },
        new Vector2[] { Vector2.Zero, new(4, 0), new(4, 4), new(2, 1), new(0, 4) },
        new Vector2[] { Vector2.Zero, new(1, 0), new(2, 0) },
    };

    [Theory]
    [MemberData(nameof(NotConvexCounterClockwise))]
    public static void Constructor_NotConvexCounterClockwise_Throws(Vector2[] corners) =>
        Assert.Throws<ArgumentException>(() => new ConvexOutline(corners));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 1)]
    [InlineData(-1.5f, 0.5f)]
    public static void DistanceTo_InsideOrOnTheEdge_Zero(float x, float y) =>
        Assert.Equal(0, Wide.DistanceTo(new Vector2(x, y)));

    [Theory]
    [InlineData(3, 0, 1)]
    [InlineData(0, -3, 2)]
    [InlineData(5, 5, 5)]
    public static void DistanceTo_Outside_MeasuresToTheNearestEdgeOrCorner(float x, float y, float expected) =>
        Assert.Equal(expected, Wide.DistanceTo(new Vector2(x, y)), 5);

    [Fact]
    public static void Rectangle_AnyPositiveSize_AreaIsWidthTimesHeight() =>
        Prop.ForAll(
                Gen.Choose(1, 4000).Select(value => value / 100f).Two().ToArbitrary(),
                size =>
                {
                    var area = ConvexOutline.Rectangle(new Vector2(size.Item1, size.Item2)).Area;
                    return Math.Abs(area - ((double)size.Item1 * size.Item2)) < 1e-3;
                })
            .QuickCheckThrowOnFailure();
}

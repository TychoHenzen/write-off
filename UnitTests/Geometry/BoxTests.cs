using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>A 2 by 4 by 6 m box centred on (10, 0, 0).</summary>
public sealed class BoxTests
{
    private static readonly Box Box = new(new Vector3(10, 0, 0), new Vector3(2, 4, 6));

    [Theory]
    [InlineData(10, 0, 0)]
    [InlineData(11, 2, -3)]
    public static void Contains_InsideOrOnAFace_True(float x, float y, float z) =>
        Assert.True(Box.Contains(new Vector3(x, y, z)));

    [Theory]
    [InlineData(11.1f, 0, 0)]
    [InlineData(10, -2.1f, 0)]
    [InlineData(10, 0, 3.1f)]
    public static void Contains_PastAnyFace_False(float x, float y, float z) =>
        Assert.False(Box.Contains(new Vector3(x, y, z)));

    [Theory]
    [InlineData(10, 0, 0)]
    [InlineData(11.5f, 2.5f, -3.5f)]
    public static void Overlaps_ABoxSharingSomeSpace_True(float x, float y, float z) =>
        Assert.True(Box.Overlaps(new Box(new Vector3(x, y, z), new Vector3(2, 2, 2))));

    [Theory]
    [InlineData(12, 0, 0)]
    [InlineData(10, -3, 0)]
    [InlineData(10, 0, 4)]
    public static void Overlaps_ABoxThatOnlyTouchesAFace_False(float x, float y, float z) =>
        Assert.False(Box.Overlaps(new Box(new Vector3(x, y, z), new Vector3(2, 2, 2))));

    [Fact]
    public static void Around_Points_TheSmallestBoxThatHoldsThem() =>
        Assert.Equal(Box, Box.Around([new(9, 2, 0), new(11, -2, -3), new(10, 0, 3)]));

    [Fact]
    public static void ClosestPoint_Inside_ThePointItself() =>
        Assert.Equal(new Vector3(10.5f, 1, -2), Box.ClosestPoint(new Vector3(10.5f, 1, -2)));

    [Fact]
    public static void ClosestPoint_Outside_ThePointOnTheBoxNearestIt() =>
        Assert.Equal(new Vector3(11, 2, 1), Box.ClosestPoint(new Vector3(20, 5, 1)));
}

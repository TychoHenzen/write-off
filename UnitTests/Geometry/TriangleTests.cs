using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>The triangle with corners (0, 0, 0), (1, 0, 0) and (0, 1, 0), lying flat in the z = 0 plane.</summary>
public sealed class TriangleTests
{
    private static readonly Triangle Flat = new(Vector3.Zero, Vector3.UnitX, Vector3.UnitY);

    [Fact]
    public static void Hit_RayAcrossTheMiddle_GivesTheDistanceToThePlane() =>
        Assert.Equal(2f, Flat.Hit(new Vector3(0.25f, 0.25f, -2), Vector3.UnitZ));

    [Fact]
    public static void Hit_RayFromTheOtherSide_GivesTheSameDistance() =>
        Assert.Equal(2f, Flat.Hit(new Vector3(0.25f, 0.25f, 2), -Vector3.UnitZ));

    [Theory]
    [InlineData(-0.5f, 0.25f)]
    [InlineData(0.25f, -0.5f)]
    [InlineData(0.75f, 0.75f)]
    public static void Hit_RayPastAnEdge_Misses(float x, float y) =>
        Assert.Null(Flat.Hit(new Vector3(x, y, -2), Vector3.UnitZ));

    [Fact]
    public static void Hit_RayAlongThePlane_Misses() =>
        Assert.Null(Flat.Hit(new Vector3(-1, 0.25f, 0), Vector3.UnitX));

    [Fact]
    public static void Hit_RayPointingAway_Misses() =>
        Assert.Null(Flat.Hit(new Vector3(0.25f, 0.25f, 2), Vector3.UnitZ));
}

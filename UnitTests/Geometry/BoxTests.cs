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
}

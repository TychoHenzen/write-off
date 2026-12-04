using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class ValueNoiseTests
{
    private static readonly Vector3 Point = new(3.25f, -7.5f, 11.75f);

    [Fact]
    public static void At_AnyPointAndSeed_StaysBetweenMinusOneAndOne() =>
        Prop.ForAll<short, short, short>((x, y, z) =>
            {
                var value = ValueNoise.At(new Vector3(x, y, z) / 7f, x * z);
                return value is >= -1 and <= 1;
            })
            .QuickCheckThrowOnFailure();

    [Fact]
    public static void At_SamePointAndSeed_GivesTheSameValue() =>
        Assert.Equal(ValueNoise.At(Point, 5), ValueNoise.At(Point, 5));

    [Fact]
    public static void At_AnotherSeed_GivesAnotherValue() =>
        Assert.NotEqual(ValueNoise.At(Point, 5), ValueNoise.At(Point, 6));

    [Fact]
    public static void At_ManyPoints_SpreadsAcrossTheRange()
    {
        var values = Enumerable.Range(0, 400).Select(step => ValueNoise.At(new Vector3(step * 0.37f, 0, 0), 1));

        Assert.InRange(values.Min(), -1, -0.5f);
        Assert.InRange(values.Max(), 0.5f, 1);
    }

    [Fact]
    public static void At_NearbyPoints_GiveNearbyValues() =>
        Prop.ForAll<short, short, short>((x, y, z) =>
            {
                var point = new Vector3(x, y, z) / 13f;
                var step = ValueNoise.At(point + new Vector3(1e-3f), 2) - ValueNoise.At(point, 2);
                return MathF.Abs(step) < 0.02f;
            })
            .QuickCheckThrowOnFailure();
}

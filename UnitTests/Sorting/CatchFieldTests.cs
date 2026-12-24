using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The test catch field pulls at 3 m/s^2, around a 2 m box centred on (4, 0, 0).</summary>
public sealed class CatchFieldTests
{
    private static readonly CatchField Field = Drops.Rules.Catch;

    private static readonly Box Box = new(new Vector3(4, 0, 0), new Vector3(2, 2, 2));

    [Fact]
    public static void PullOn_CenterInside_None() =>
        Assert.Equal(Vector3.Zero, Field.PullOn(Box, new Vector3(4.5f, 0, 0)));

    [Fact]
    public static void PullOn_CenterOnAFace_None() =>
        Assert.Equal(Vector3.Zero, Field.PullOn(Box, new Vector3(5, 0, 0)));

    [Fact]
    public static void PullOn_CenterOutside_TowardTheBoxCentreAtThePull() =>
        AssertVector.Near(new Vector3(0, -3, 0), Field.PullOn(Box, new Vector3(4, 5, 0)));

    [Fact]
    public static void Problems_NoPull_SaysSo() =>
        Assert.Equal(
            ["catch.pull must be above 0, was 0"],
            (Drops.WithRecovery with { Catch = Field with { Pull = 0 } }).Problems());
}

using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>The test grapple reels 0.5 m a notch, no shorter than 1.5 m and no longer than its 15 m range.</summary>
public sealed class TetherReelTests
{
    [Theory]
    [InlineData(1, 3.5f)]
    [InlineData(2, 3)]
    [InlineData(-2, 5)]
    public static void Reeled_Notches_HalfAMetreEach(int notches, float expected) =>
        Assert.Equal(expected, Reeled(4, notches));

    [Fact]
    public static void Reeled_InPastTheShortest_StopsAtTheMinLength() => Assert.Equal(1.5f, Reeled(4, 10));

    [Fact]
    public static void Reeled_OutPastTheRange_StopsAtTheRange() => Assert.Equal(15, Reeled(14, -10));

    [Fact]
    public static void Reeled_InWhileShorterThanTheMin_KeepsItsLength() => Assert.Equal(1, Reeled(1, 1));

    [Fact]
    public static void Reeled_OutWhileShorterThanTheMin_PaysOutToTheMin() => Assert.Equal(1.5f, Reeled(1, -1));

    private static float Reeled(float length, int notches)
    {
        var tether = new Tether { Part = new PartId("light"), Anchor = default, Length = length, Mass = 60 };
        return tether.Reeled(notches, ToolNumbers.Grapple).Length;
    }
}

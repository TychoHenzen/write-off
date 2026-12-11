using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class LongRangeScanTests
{
    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_MassRangeHoldsTheTrueMass()
    {
        var hauler = Hauled.Definition(1);
        var trueMass = hauler.Mass();

        var mass = LongRangeScan.Of(hauler).Mass;

        Assert.InRange(trueMass, mass.Low, mass.High);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_MassIsARangeNotAnExactValue()
    {
        var mass = LongRangeScan.Of(Hauled.Definition(1)).Mass;

        Assert.True(mass.High > mass.Low, $"mass reads {mass.Low} to {mass.High}, which has no error bars");
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOneHauler_MassGiveOrTakeIsAtLeastATenthOfTheTrueMass()
    {
        var hauler = Hauled.Definition(1);
        var trueMass = hauler.Mass();

        var mass = LongRangeScan.Of(hauler).Mass;

        // ASSUMPTION: the example's "mass 1,400 t, give or take 200 t" is about a seventh; a tenth is the least that
        // still reads as an estimate rather than the exact mass the player only learns by opening the ship.
        var giveOrTake = (mass.High - mass.Low) / 2;
        Assert.True(
            giveOrTake >= trueMass / 10,
            $"mass reads {mass.Low:0} to {mass.High:0} t, give or take {giveOrTake:0} t of {trueMass:0} t");
    }
}

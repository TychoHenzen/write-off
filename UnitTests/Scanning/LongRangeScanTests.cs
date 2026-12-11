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
}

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
        var trueMass = hauler.Parts.Sum(part => part.Mass());

        var mass = LongRangeScan.Of(hauler).Mass;

        Assert.InRange(trueMass, mass.Low, mass.High);
    }
}

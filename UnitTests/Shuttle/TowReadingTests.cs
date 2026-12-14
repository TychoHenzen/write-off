using WriteOff.Core.Readouts;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

public sealed class TowReadingTests
{
    [Fact]
    [Trait("Example", "E8")]
    public static void Lines_WreckSpinningAndUndamaged_NameTheSpinAndTheValue()
    {
        var damage = Towed.Fresh();

        var lines = TowReading.Lines(0.55f, damage);

        Assert.Equal("Spin 0.55 rad/s", lines[1]);
        Assert.Equal(Wording.Invariant($"Value {damage.Value:N0} cr, lost 0 cr"), lines[2]);
        Assert.Equal($"Crushed 0 of {damage.Parts} parts", lines[3]);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Lines_AfterAHit_ShowTheLowerValueAndTheCrushedParts()
    {
        var damage = Towed.Fresh();
        var before = TowReading.Lines(0, damage)[2];
        damage.Hit(Towed.Richest.Center, Towed.Towing.CrushSpeed);

        var lines = TowReading.Lines(0, damage);

        Assert.NotEqual(before, lines[2]);
        Assert.DoesNotContain("lost 0 cr", lines[2], StringComparison.Ordinal);
        Assert.Equal($"Crushed {damage.Crushed} of {damage.Parts} parts", lines[3]);
    }
}

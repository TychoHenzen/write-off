using WriteOff.Core.Field;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;

/// <summary>The field strip leaves crew remains in the wreck, because only the recovery bay takes them.</summary>
public sealed class FieldStripRemainsTests
{
    [Fact]
    [Trait("Example", "E9")]
    public static void Of_WreckWithCrewRemains_NeverOffersTheSuitsToTheNet()
    {
        var seed = Remained.Named;
        var suits = Remained.In(seed).Select(part => part.Id).ToList();
        var strip = FieldWrecks.Of(seed);

        var offered = strip.State.Left.Intersect(suits);

        Assert.NotEmpty(suits);
        Assert.Empty(offered);
        Assert.Contains(Hauled.Definition(seed).Parts, part => part.Look == Remains.Look);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Hold_WreckWithCrewRemains_CutsNoSuitHoweverLongItIsHeld()
    {
        var seed = Remained.Named;
        var strip = FieldWrecks.Of(seed);
        var net = new CargoNet(FieldWrecks.Field);

        var cut = Enumerable.Range(0, strip.Left).Select(_ => strip.Hold(FieldWrecks.CutSeconds, net).Cut?.Id);

        Assert.DoesNotContain(cut, id => id is not null && id.EndsWith("-remains", StringComparison.Ordinal));
    }
}

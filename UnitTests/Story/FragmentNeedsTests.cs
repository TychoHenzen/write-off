using WriteOff.Core.Generation;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class FragmentNeedsTests
{
    private static readonly GeneratedShip Burnt = Hauled.Ship(Hauled.Burnt);

    [Fact]
    public static void Fits_NoNeeds_FitsAnyShip() => Assert.True(new FragmentNeeds().Fits(Burnt));

    [Fact]
    public static void Fits_TheShipsOwnMakerAndEra_Fits() =>
        Assert.True(new FragmentNeeds { Maker = Burnt.Stats.Maker, Era = Burnt.Stats.Era }.Fits(Burnt));

    [Fact]
    public static void Fits_AnotherEra_DoesNotFit()
    {
        var other = Burnt.Stats.Era == ShipEra.Early ? ShipEra.Middle : ShipEra.Early;

        Assert.False(new FragmentNeeds { Era = other }.Fits(Burnt));
    }

    [Fact]
    public static void Fits_AFireOnAShipThatBurnt_FitsButNoFireDoesNot()
    {
        Assert.True(new FragmentNeeds { Fire = true }.Fits(Burnt));
        Assert.False(new FragmentNeeds { Fire = false }.Fits(Burnt));
    }

    [Fact]
    public static void Fits_ALaunchedPod_FitsOnlyAShipWhoseCrewLaunchedOne()
    {
        var launched = Hauled.Ship(Enumerable.Range(1, 200).First(seed => Hauled.Ship(seed).Escape.AnyLaunched));
        var docked = Hauled.Ship(Enumerable.Range(1, 200).First(seed => !Hauled.Ship(seed).Escape.AnyLaunched));

        Assert.True(new FragmentNeeds { PodLaunched = true }.Fits(launched));
        Assert.False(new FragmentNeeds { PodLaunched = true }.Fits(docked));
    }
}

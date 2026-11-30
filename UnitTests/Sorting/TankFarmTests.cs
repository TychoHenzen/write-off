using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class TankFarmTests
{
    [Fact]
    public static void Contents_NothingPumped_Empty() => Assert.Empty(new TankFarm().Contents);

    [Fact]
    public static void Pump_SameFluidTwice_AddsUpInOneTank()
    {
        var tanks = new TankFarm();

        tanks.Pump([Tanks.Of(Tanks.Fuel, 400)]);
        tanks.Pump([Tanks.Of(Tanks.Fuel, 100)]);

        Assert.Equal([Tanks.Of(Tanks.Fuel, 500)], tanks.Contents);
    }

    [Fact]
    public static void Contents_TwoFluids_InIdOrder()
    {
        var tanks = new TankFarm();

        tanks.Pump([Tanks.Of(Tanks.Water, 20), Tanks.Of(Tanks.Fuel, 400)]);

        Assert.Equal([Tanks.Of(Tanks.Fuel, 400), Tanks.Of(Tanks.Water, 20)], tanks.Contents);
    }
}

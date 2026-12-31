using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SuitAirTests
{
    private static readonly DistressTunables Tunables = DataFile.Load<DistressTunables>("distress.json");

    [Fact]
    [Trait("Example", "E15")]
    public static void Readout_FullSuit_ShowsThreeHoursLeft()
    {
        var air = new SuitAir(Tunables);

        var line = air.Readout;

        Assert.Equal("Suit air 3 h 0 min left", line);
    }

    [Fact]
    public static void Low_FullSuitIsFalse_AndTheConfiguredReserveIsTrue()
    {
        var air = new SuitAir(Tunables);

        Assert.Equal(false, air.Low);
        air.DropToLow(new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 });

        Assert.Equal(true, air.Low);
    }
}

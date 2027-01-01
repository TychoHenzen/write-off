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
    public static void RemainingFraction_TracksTheActualReserveAndClampsAtEmpty()
    {
        var air = new SuitAir(Tunables);
        Assert.Equal(1, air.RemainingFraction);
        air.UsedSeconds = Tunables.SuitAirSeconds / 2;
        Assert.Equal(0.5, air.RemainingFraction);
        air.UsedSeconds = Tunables.SuitAirSeconds * 2;
        Assert.Equal(0, air.RemainingFraction);
    }

    [Fact]
    public static void Low_FullSuitIsFalse_AndTheConfiguredReserveIsTrue()
    {
        var air = new SuitAir(Tunables);

        Assert.False(air.Low);
        air.DropToLow(new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 });

        Assert.True(air.Low);
    }
}

using WriteOff.Core.Power;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>A salvaged battery bank installed in the station.</summary>
public sealed class StationDayBatteryTests
{
    private static readonly StationPower Power = new(DataFile.Load<PowerTunables>("power.json"));

    [Fact]
    [Trait("Example", "E5")]
    public static void WithBatteryBank_LengthensThePowerAndCostsNoCredits()
    {
        var today = Trading.FirstDay();

        var installed = today.WithBatteryBank();

        Assert.Equal(today.Credits, installed.Credits);
        Assert.Equal(today.Stock, installed.Stock);
        Assert.Equal("Power through the shadow: 3 h of 4 h", Power.Line(today.BatteryBanks));
        Assert.Equal("Power through the shadow: 4 h of 4 h, 1 h to spare", Power.Line(installed.BatteryBanks));
    }
}

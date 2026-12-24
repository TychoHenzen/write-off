using WriteOff.Core.Power;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Power;

/// <summary>The shipped power file loads with the starting values of #122, and refuses a value of 0.</summary>
public sealed class PowerTunablesTests
{
    [Fact]
    public static void PowerJson_Loads_TheStartingValuesOfTheShadowPass()
    {
        var power = DataFile.Load<PowerTunables>("power.json");

        Assert.Equal(600, power.ShadowStartsAfterSeconds);
        Assert.Equal(60, power.SecondsPerShadowHour);
        Assert.Equal(4, power.ShadowHours);
        Assert.Equal(3, power.FuelCellHours);
        Assert.Equal(2, power.BatteryBankHours);
        Assert.Equal(3, power.PlugReach);
    }

    [Theory]
    [InlineData("\"shadow_starts_after_seconds\": 600", "shadow_starts_after_seconds")]
    [InlineData("\"seconds_per_shadow_hour\": 60", "seconds_per_shadow_hour")]
    [InlineData("\"shadow_hours\": 4", "shadow_hours")]
    [InlineData("\"fuel_cell_hours\": 3", "fuel_cell_hours")]
    [InlineData("\"battery_bank_hours\": 2", "battery_bank_hours")]
    [InlineData("\"install_notice_seconds\": 8", "install_notice_seconds")]
    [InlineData("\"plug_reach\": 3", "plug_reach")]
    public static void Problems_AValueOfZero_NamesIt(string line, string name) =>
        Assert.Contains(
            $"{name} must be above 0",
            DataFile.ProblemOf<PowerTunables>("power.json", new DataFile.Edit(line, $"\"{name}\": 0")));
}

using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepHealthTests
{
    private readonly record struct NightCase(double FoodKcal, double WaterLitres, double Health, double StartingHealth);

    private static readonly SurvivalTunables Tunables = DataFile.Load<SurvivalTunables>("survival.json");
    private static readonly Upkeep StationUpkeep = new(Tunables);

    [Fact]
    [Trait("Example", "E1")]
    public static void EndDay_SecondNightWithoutWater_LosesTwentyFiveHealth()
    {
        var firstDay = StationUpkeep.FirstDay();
        var firstNight = StationUpkeep.EndDay(firstDay with
        {
            Stored = firstDay.Stored with { WaterLitres = Tunables.DailyWaterLitres },
        });

        var secondNight = StationUpkeep.EndDay(firstNight);

        Assert.Equal(100, firstNight.Stored.Health);
        Assert.Equal(0, secondNight.Stored.WaterLitres);
        Assert.Equal(75, secondNight.Stored.Health);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void EndDay_WithoutFood_LosesTenHealth() =>
        AssertHealthAfterNight(new NightCase(0, Tunables.DailyWaterLitres, 90, 100));

    [Fact]
    [Trait("Example", "E3")]
    public static void EndDay_WithoutFoodOrWater_LosesThirtyFiveHealth() =>
        AssertHealthAfterNight(new NightCase(0, 0, 65, 100));

    [Fact]
    public static void EndDay_WithFoodAndWaterInStore_KeepsHealth() =>
        AssertHealthAfterNight(new NightCase(Tunables.DailyFoodKcal, Tunables.DailyWaterLitres, 100, 100));

    [Fact]
    public static void EndDay_HealthLossCannotTakeHealthBelowZero() =>
        AssertHealthAfterNight(new NightCase(Tunables.DailyFoodKcal, 0, 0, 20));

    private static void AssertHealthAfterNight(NightCase night)
    {
        var firstDay = StationUpkeep.FirstDay();
        var today = firstDay with
        {
            Stored = firstDay.Stored with
            {
                Health = night.StartingHealth,
                FoodKcal = night.FoodKcal,
                WaterLitres = night.WaterLitres,
            },
        };

        Assert.Equal(night.Health, StationUpkeep.EndDay(today).Stored.Health);
    }
}

using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepHealthTests
{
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
        AssertHealthAfterNight(foodKcal: 0, waterLitres: Tunables.DailyWaterLitres, health: 90);

    [Fact]
    [Trait("Example", "E3")]
    public static void EndDay_WithoutFoodOrWater_LosesThirtyFiveHealth() =>
        AssertHealthAfterNight(foodKcal: 0, waterLitres: 0, health: 65);

    [Fact]
    public static void EndDay_WithFoodAndWaterInStore_KeepsHealth() =>
        AssertHealthAfterNight(foodKcal: Tunables.DailyFoodKcal, waterLitres: Tunables.DailyWaterLitres, health: 100);

    [Fact]
    public static void EndDay_HealthLossCannotTakeHealthBelowZero() =>
        AssertHealthAfterNight(foodKcal: Tunables.DailyFoodKcal, waterLitres: 0, health: 0, startingHealth: 20);

    private static void AssertHealthAfterNight(
        double foodKcal,
        double waterLitres,
        double health,
        double startingHealth = 100)
    {
        var firstDay = StationUpkeep.FirstDay();
        var today = firstDay with
        {
            Stored = firstDay.Stored with { Health = startingHealth, FoodKcal = foodKcal, WaterLitres = waterLitres },
        };

        Assert.Equal(health, StationUpkeep.EndDay(today).Stored.Health);
    }
}

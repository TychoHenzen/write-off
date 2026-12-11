namespace WriteOff.Core.Survival;

/// <summary>Uses up the station's supplies as the days pass.</summary>
public sealed class Upkeep(SurvivalTunables tunables)
{
    /// <summary>Lets one day pass: the player eats, drinks and breathes from <paramref name="stored"/>.</summary>
    public DayUpkeep PassDay(Supplies stored, Diet diet) =>
        new(
            stored with
            {
                FoodKcal = stored.FoodKcal - tunables.DailyFoodKcal,
                WaterLitres = stored.WaterLitres - tunables.DailyWaterLitres,
                OxygenKg = stored.OxygenKg - tunables.DailyOxygenKg,
            },
            diet == Diet.Fresh ? tunables.FreshFoodMorale : 0,
            diet == Diet.Fresh ? tunables.FreshFoodCost : tunables.RationBricksCost);
}

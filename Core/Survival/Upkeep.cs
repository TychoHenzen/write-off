namespace WriteOff.Core.Survival;

/// <summary>Uses up the station's supplies as the days pass.</summary>
public sealed class Upkeep(SurvivalTunables tunables)
{
    /// <summary>The first day: the station's starting store, no morale gained yet, and ration bricks to eat.</summary>
    // ASSUMPTION: the GDD sets no first diet, so the player starts on the cheaper food and picks fresh food.
    public StationDay FirstDay() =>
        new()
        {
            Number = 1,
            Stored = tunables.StartingSupplies,
            Morale = 0,
            Diet = Diet.RationBricks,
            FoodSpent = 0,
        };

    /// <summary>Ends <paramref name="today"/>: the player eats, drinks and breathes, and the next day starts.</summary>
    public StationDay EndDay(StationDay today)
    {
        var day = PassDay(today.Stored, today.Diet);
        return today with
        {
            Number = today.Number + 1,
            Stored = day.Supplies,
            Morale = today.Morale + day.MoraleGain,
            FoodSpent = today.FoodSpent + day.FoodCost,
        };
    }

    /// <summary>Lets one day pass: the player eats, drinks and breathes from <paramref name="stored"/>.</summary>
    public DayUpkeep PassDay(Supplies stored, Diet diet) =>
        new(
            stored with
            {
                FoodKcal = Left(stored.FoodKcal, tunables.DailyFoodKcal),
                WaterLitres = Left(stored.WaterLitres, tunables.DailyWaterLitres),
                OxygenKg = Left(stored.OxygenKg, tunables.DailyOxygenKg),
            },
            diet == Diet.FreshFood ? tunables.FreshFoodMorale : 0,
            diet == Diet.FreshFood ? tunables.FreshFoodCost : tunables.RationBricksCost);

    // ASSUMPTION: a store stops at empty. What running short does to the player is the shortage slice of #133.
    private static double Left(double stored, double used) => Math.Max(0, stored - used);
}

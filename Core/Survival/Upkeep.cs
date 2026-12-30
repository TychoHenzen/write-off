namespace WriteOff.Core.Survival;

/// <summary>Uses up the station's supplies as the days pass.</summary>
public sealed class Upkeep(SurvivalTunables tunables)
{
    /// <summary>The first day: the station's starting store and no morale gained yet.</summary>
    public StationDay FirstDay() =>
        new()
        {
            Number = 1,
            Stored = tunables.StartingSupplies,
            Morale = 0,
        };

    /// <summary>Ends <paramref name="today"/>: the player uses a day of each need, and the next day starts.</summary>
    public StationDay EndDay(StationDay today)
    {
        var day = PassDay(today.Stored);
        var healthLoss = (today.Stored.WaterLitres <= 0 ? tunables.WaterHealthLoss : 0)
            + (today.Stored.FoodKcal <= 0 ? tunables.FoodHealthLoss : 0);
        return today with
        {
            Number = today.Number + 1,
            Stored = day.Supplies with { Health = Math.Max(0, today.Stored.Health - healthLoss) },
            Morale = today.Morale + day.MoraleGain,
        };
    }

    /// <summary>
    /// Lets one day pass: the player eats, drinks and breathes from <paramref name="stored"/>, and the station and the
    /// suit use their power and stock.
    /// </summary>
    // ASSUMPTION: the GDD sets no eating order, so the best food in store is eaten first.
    public DayUpkeep PassDay(Supplies stored)
    {
        var daily = tunables.DailyFoodKcal;
        var fresh = Math.Min(stored.FreshKcal, daily);
        var standard = Math.Min(Left(stored.FoodKcal - stored.FreshKcal, stored.BrickKcal), daily - fresh);
        var bricks = Math.Min(stored.BrickKcal, daily - fresh - standard);
        var morale = ((tunables.FreshFoodMorale * fresh) - (tunables.RationBricksMoraleLoss * bricks)) / daily;
        var left = stored with
        {
            FoodKcal = Left(stored.FoodKcal, daily),
            FreshKcal = stored.FreshKcal - fresh,
            BrickKcal = stored.BrickKcal - bricks,
            WaterLitres = Left(stored.WaterLitres, tunables.DailyWaterLitres),
            OxygenKg = Left(stored.OxygenKg, tunables.DailyOxygenKg),
            PowerKwh = Left(stored.PowerKwh, tunables.DailyPowerKwh),
            SuitKits = Left(stored.SuitKits, tunables.DailySuitKits),
        };
        return new(left, morale);
    }

    // ASSUMPTION: a store stops at empty. What running short does to the player is the shortage slice of #133.
    private static double Left(double stored, double used) => Math.Max(0, stored - used);
}

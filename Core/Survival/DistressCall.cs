using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>The rescue that ends a day on which the station's air and then the suit air have run out.</summary>
public sealed class DistressCall(SurvivalTunables survival, DistressTunables tunables)
{
    /// <summary>
    /// The next morning after <paramref name="today"/>: the Tender took the player in, and the stores are cut.
    /// </summary>
    public StationDay Rescue(StationDay today) =>
        today with
        {
            Number = today.Number + 1,
            Stored = new Supplies
            {
                FoodKcal = Remaining(today.Stored.FoodKcal, survival.DailyFoodKcal),
                WaterLitres = Remaining(today.Stored.WaterLitres, survival.DailyWaterLitres),
                OxygenKg = Remaining(today.Stored.OxygenKg, survival.DailyOxygenKg),
            },
        };

    /// <summary>
    /// The notice that explains the rescue of <paramref name="today"/>: who took the player in, that the wreck in the
    /// jaws is lost, and what the food and water lost.
    /// </summary>
    public string Notice(StationDay today)
    {
        var before = today.Stored;
        var after = Rescue(today).Stored;
        string[] lines =
        [
            "The Tender took you in",
            "The wreck in the jaws is lost",
            Wording.Invariant($"Food: lost {before.FoodKcal - after.FoodKcal:N0} kcal"),
            Wording.Invariant($"Water: lost {before.WaterLitres - after.WaterLitres:0.#} L"),
        ];
        return string.Join('\n', lines);
    }

    /// <summary>What a store holds after the rescue's cut, but never less than the fewest days of its use.</summary>
    private double Remaining(double stored, double dailyUse) =>
        Math.Max(stored * (1 - tunables.SupplyLossFraction), tunables.MinimumDays * dailyUse);
}

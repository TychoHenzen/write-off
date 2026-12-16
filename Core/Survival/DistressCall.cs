using System.Globalization;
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
    /// jaws is lost, and what each store lost, or that the rescue raised it to the fewest days of its use.
    /// </summary>
    public string Notice(StationDay today)
    {
        var before = today.Stored;
        var after = Rescue(today).Stored;
        string[] lines =
        [
            "The Tender took you in",
            "The wreck in the jaws is lost",
            StoreLine("Food", before.FoodKcal - after.FoodKcal, "#,0 kcal"),
            StoreLine("Water", before.WaterLitres - after.WaterLitres, "0.# L"),
            StoreLine("Oxygen", before.OxygenKg - after.OxygenKg, "0.## kg"),
        ];
        return string.Join('\n', lines);
    }

    // One store's line: what it lost, as a number format with its unit words it. A store that lost less than nothing
    // was raised to the fewest days, because the cut would have left it with less.
    private string StoreLine(string store, double lost, string format) =>
        lost < 0
            ? Wording.Invariant($"{store}: raised to {tunables.MinimumDays:0.#} days")
            : $"{store}: lost {lost.ToString(format, CultureInfo.InvariantCulture)}";

    /// <summary>What a store holds after the rescue's cut, but never less than the fewest days of its use.</summary>
    private double Remaining(double stored, double dailyUse) =>
        Math.Max(stored * (1 - tunables.SupplyLossFraction), tunables.MinimumDays * dailyUse);
}

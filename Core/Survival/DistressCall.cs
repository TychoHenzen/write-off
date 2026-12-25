using System.Globalization;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>The rescue that ends a day on which the station's air and then the suit air have run out.</summary>
public sealed class DistressCall(SurvivalTunables survival, DistressTunables tunables, HealthTunables health)
{
    /// <summary>One store as the rescue found it and left it, and how its amount is written.</summary>
    private readonly record struct Store(string Name, string Format, double Before, double After);

    /// <summary>How long the notice of the rescue stays on the screen, in seconds of play.</summary>
    public double NoticeSeconds => tunables.NoticeSeconds;

    /// <summary>
    /// <paramref name="today"/> with the stores a player has just before the station's air runs out: food and water
    /// for the days <c>stores_days</c> sets, and no oxygen, so the suit air runs down next.
    /// </summary>
    public StationDay WithoutAir(StationDay today) =>
        today with
        {
            Stored = today.Stored.WithFood(tunables.StoresDays * survival.DailyFoodKcal) with
            {
                WaterLitres = tunables.StoresDays * survival.DailyWaterLitres,
                OxygenKg = 0,
            },
        };

    /// <summary>
    /// The next morning after <paramref name="today"/>: the Tender took the player in, and the stores are cut.
    /// </summary>
    public StationDay Rescue(StationDay today) =>
        today with
        {
            Number = today.Number + 1,
            Stored = today.Stored.WithFood(Remaining(today.Stored.FoodKcal, survival.DailyFoodKcal)) with
            {
                WaterLitres = Remaining(today.Stored.WaterLitres, survival.DailyWaterLitres),
                OxygenKg = Remaining(today.Stored.OxygenKg, survival.DailyOxygenKg),
                Health = today.Stored.Health <= 0 ? health.RescueHealth : today.Stored.Health,
            },
        };

    /// <summary>
    /// The notice that explains the rescue of <paramref name="today"/>: that the distress call was answered by the
    /// Tender, that the wreck in the jaws is lost (or that the jaws were empty, so no wreck is), and what each store
    /// lost and what share of it that was, or that the rescue raised it to the fewest days of its use.
    /// </summary>
    public string Notice(StationDay today, JawsState jaws)
    {
        var before = today.Stored;
        var after = Rescue(today).Stored;
        var lines = new List<string>
        {
            "Your distress call was answered: the Tender took you in",
            jaws == JawsState.Full ? "The wreck in your jaws is lost" : "Your jaws were empty, so no wreck is lost",
            Line(new Store("Food", "#,0 kcal", before.FoodKcal, after.FoodKcal)),
            Line(new Store("Water", "0.# L", before.WaterLitres, after.WaterLitres)),
            Line(new Store("Oxygen", "0.## kg", before.OxygenKg, after.OxygenKg)),
        };
        if (before.Health <= 0)
        {
            lines.Add("Your injuries were treated");
        }
        return string.Join('\n', lines);
    }

    // One store's line. A store that lost less than nothing was raised to the fewest days, because the cut would have
    // left it with less. The share is what the store really lost, which is the rescue's fraction unless the fewest
    // days held part of the cut back.
    private string Line(Store store)
    {
        var lost = store.Before - store.After;
        return lost < 0
            ? Wording.Invariant($"{store.Name}: raised to {tunables.MinimumDays:0.#} days")
            : $"{store.Name}: lost {lost.ToString(store.Format, CultureInfo.InvariantCulture)} "
              + Wording.Invariant($"({lost / store.Before:0%})");
    }

    /// <summary>What a store holds after the rescue's cut, but never less than the fewest days of its use.</summary>
    private double Remaining(double stored, double dailyUse) =>
        Math.Max(stored * (1 - tunables.SupplyLossFraction), tunables.MinimumDays * dailyUse);
}

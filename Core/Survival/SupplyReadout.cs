using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>
/// The supplies panel's text: the day, each store with what a day uses of it, the medical treatments, morale and the
/// food eaten next.
/// </summary>
public static class SupplyReadout
{
    /// <summary>One line each for the day, the stores, morale and the next meal.</summary>
    public static string Of(StationDay today, SurvivalTunables tunables)
    {
        var stored = today.Stored;
        string[] lines =
        [
            Wording.Invariant($"Day {today.Number}"),
            Wording.Invariant($"Food {stored.FoodKcal:N0} kcal, uses {tunables.DailyFoodKcal:N0} kcal a day"),
            Wording.Invariant($"Water {stored.WaterLitres:0.#} L, uses {tunables.DailyWaterLitres:0.#} L a day"),
            Wording.Invariant($"Oxygen {stored.OxygenKg:0.##} kg, uses {tunables.DailyOxygenKg:0.##} kg a day"),
            Wording.Invariant($"Power {stored.PowerKwh:0.#} kWh, uses {tunables.DailyPowerKwh:0.#} kWh a day"),
            Wording.Invariant($"Suit stock {stored.SuitKits:0.#} kits, uses {tunables.DailySuitKits:0.#} a day"),
            Wording.Invariant($"Medical treatments {stored.MedicalTreatments:0.#}"),
            Wording.Invariant($"Health {stored.Health:0.#} of 100"),
            Wording.Invariant($"Morale {today.Morale:0.#}"),
            $"Next meal: {Meal(stored)}",
        ];
        return string.Join('\n', lines);
    }

    private static string Meal(Supplies stored)
    {
        if (stored.FoodKcal <= 0)
        {
            return "nothing";
        }

        return stored.NextMeal switch
        {
            FoodGrade.Fresh => "fresh food",
            FoodGrade.RationBricks => "ration bricks",
            _ => "standard packs",
        };
    }
}

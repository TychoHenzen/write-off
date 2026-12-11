using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>
/// The supplies panel's text: the day, each store with what a day uses of it, morale, and the two foods to choose
/// between with what each costs and does.
/// </summary>
public static class SupplyReadout
{
    /// <summary>One line each for the day, food, water, oxygen and morale, then the diet and both foods.</summary>
    public static string Of(StationDay today, SurvivalTunables tunables)
    {
        var stored = today.Stored;
        string[] lines =
        [
            Wording.Invariant($"Day {today.Number}"),
            Wording.Invariant($"Food {stored.FoodKcal:N0} kcal, uses {tunables.DailyFoodKcal:N0} kcal a day"),
            Wording.Invariant($"Water {stored.WaterLitres:0.#} L, uses {tunables.DailyWaterLitres:0.#} L a day"),
            Wording.Invariant($"Oxygen {stored.OxygenKg:0.##} kg, uses {tunables.DailyOxygenKg:0.##} kg a day"),
            Wording.Invariant($"Morale {today.Morale:0.#}"),
            $"Diet: {Wording.Words(today.Diet)}",
            Wording.Invariant(
                $"Fresh food: {tunables.FreshFoodCost:N0} cr a day, +{tunables.FreshFoodMorale:0.#} morale a day"),
            Wording.Invariant($"Ration bricks: {tunables.RationBricksCost:N0} cr a day, no morale"),
        ];
        return string.Join('\n', lines);
    }
}

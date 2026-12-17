using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>What one day at the station uses up, read from <c>Data/survival.json</c>.</summary>
public sealed record SurvivalTunables : ITunables
{
    /// <summary>The food a day uses up.</summary>
    public required double DailyFoodKcal { get; init; }

    /// <summary>The water a day uses up: drinking water plus water for cooking and washing.</summary>
    public required double DailyWaterLitres { get; init; }

    /// <summary>The oxygen a day uses up.</summary>
    public required double DailyOxygenKg { get; init; }

    /// <summary>
    /// How much a day on fresh food raises morale, in morale points.
    /// ASSUMPTION: the GDD gives morale no scale yet, so a point is the unit until a morale stat sets one.
    /// </summary>
    public required double FreshFoodMorale { get; init; }

    /// <summary>
    /// What a day of ration bricks costs, in credits.
    /// ASSUMPTION: the GDD sets no food prices, only that rations cost least; the Tender's prices (#134) set them.
    /// </summary>
    public required double RationBricksCost { get; init; }

    /// <summary>What a day of fresh food costs, in credits. The GDD makes fresh food the dearest.</summary>
    public required double FreshFoodCost { get; init; }

    /// <summary>
    /// What the station holds on the first day.
    /// ASSUMPTION: five days of each, so the stores run low within the MVP's 7-day run unless the player restocks.
    /// </summary>
    public required Supplies StartingSupplies { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("daily_food_kcal", DailyFoodKcal)
            .Concat(TuningChecks.Positive("daily_water_litres", DailyWaterLitres))
            .Concat(TuningChecks.Positive("daily_oxygen_kg", DailyOxygenKg))
            .Concat(TuningChecks.Positive("fresh_food_morale", FreshFoodMorale))
            .Concat(TuningChecks.Positive("ration_bricks_cost", RationBricksCost))
            .Concat(TuningChecks.Positive("fresh_food_cost", FreshFoodCost))
            .Concat(TuningChecks.Positive("starting_supplies.food_kcal", StartingSupplies.FoodKcal))
            .Concat(TuningChecks.Positive("starting_supplies.water_litres", StartingSupplies.WaterLitres))
            .Concat(TuningChecks.Positive("starting_supplies.oxygen_kg", StartingSupplies.OxygenKg))
            .Concat(TuningChecks.Positive("starting_supplies.fuel_kg", StartingSupplies.FuelKg));
}

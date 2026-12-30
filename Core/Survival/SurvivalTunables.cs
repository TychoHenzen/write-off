using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>What one day at the station uses up, read from <c>Data/survival.json</c>.</summary>
public sealed record SurvivalTunables : ITunables
{
    /// <summary>The food a day uses up.</summary>
    public required double DailyFoodKcal { get; init; }

    /// <summary>The water a day uses up: drinking water plus water for cooking and washing.</summary>
    public required double DailyWaterLitres { get; init; }

    /// <summary>The health lost each night that starts without water.</summary>
    public required double WaterHealthLoss { get; init; }

    /// <summary>The health lost each night that starts without food.</summary>
    public required double FoodHealthLoss { get; init; }

    /// <summary>The oxygen a day uses up.</summary>
    public required double DailyOxygenKg { get; init; }

    /// <summary>The power the station's base load uses in a day.</summary>
    // ASSUMPTION: the GDD sets no base load, so a day of it is 12 kWh, which only the Tender's packs are sized to.
    public required double DailyPowerKwh { get; init; }

    /// <summary>The kits of suit and tool stock a day uses up.</summary>
    public required double DailySuitKits { get; init; }

    /// <summary>
    /// How much a day on fresh food raises morale, in morale points.
    /// ASSUMPTION: the GDD gives morale no scale yet, so a point is the unit until a morale stat sets one.
    /// </summary>
    public required double FreshFoodMorale { get; init; }

    /// <summary>
    /// How much a day on ration bricks lowers morale, in morale points. The GDD calls standard packs neutral, so the
    /// bricks below them cost morale.
    /// </summary>
    public required double RationBricksMoraleLoss { get; init; }

    /// <summary>
    /// What the station holds on the first day.
    /// ASSUMPTION: five days of each, so the stores run low within the MVP's 7-day run unless the player restocks.
    /// </summary>
    public required Supplies StartingSupplies { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("daily_food_kcal", DailyFoodKcal)
            .Concat(TuningChecks.Positive("daily_water_litres", DailyWaterLitres))
            .Concat(TuningChecks.Positive("water_health_loss", WaterHealthLoss))
            .Concat(TuningChecks.Positive("food_health_loss", FoodHealthLoss))
            .Concat(TuningChecks.Positive("daily_oxygen_kg", DailyOxygenKg))
            .Concat(TuningChecks.Positive("daily_power_kwh", DailyPowerKwh))
            .Concat(TuningChecks.Positive("daily_suit_kits", DailySuitKits))
            .Concat(TuningChecks.Positive("fresh_food_morale", FreshFoodMorale))
            .Concat(TuningChecks.Positive("ration_bricks_morale_loss", RationBricksMoraleLoss))
            .Concat(StartingProblems());

    private IEnumerable<string> StartingProblems() =>
        TuningChecks.Positive("starting_supplies.food_kcal", StartingSupplies.FoodKcal)
            .Concat(TuningChecks.Positive("starting_supplies.water_litres", StartingSupplies.WaterLitres))
            .Concat(TuningChecks.Positive("starting_supplies.oxygen_kg", StartingSupplies.OxygenKg))
            .Concat(TuningChecks.Positive("starting_supplies.fuel_kg", StartingSupplies.FuelKg))
            .Concat(TuningChecks.Positive("starting_supplies.power_kwh", StartingSupplies.PowerKwh))
            .Concat(TuningChecks.Positive("starting_supplies.suit_kits", StartingSupplies.SuitKits));
}

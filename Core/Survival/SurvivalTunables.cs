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

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("daily_food_kcal", DailyFoodKcal)
            .Concat(TuningChecks.Positive("daily_water_litres", DailyWaterLitres))
            .Concat(TuningChecks.Positive("daily_oxygen_kg", DailyOxygenKg));
}

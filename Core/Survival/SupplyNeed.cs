using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>How one need reads and counts: its name, its unit, what a day uses of it and what is in store.</summary>
public sealed record SupplyNeed
{
    private static readonly IReadOnlyDictionary<SupplyKind, SupplyNeed> All = new Dictionary<SupplyKind, SupplyNeed>
    {
        [SupplyKind.Food] = new()
        {
            Label = "Food",
            Unit = "kcal",
            DailyUse = daily => daily.DailyFoodKcal,
            InStore = stored => stored.FoodKcal,
        },
        [SupplyKind.Water] = new()
        {
            Label = "Water",
            Unit = "L",
            DailyUse = daily => daily.DailyWaterLitres,
            InStore = stored => stored.WaterLitres,
        },
        [SupplyKind.Oxygen] = new()
        {
            Label = "Oxygen",
            Unit = "kg",
            DailyUse = daily => daily.DailyOxygenKg,
            InStore = stored => stored.OxygenKg,
        },
        [SupplyKind.Power] = new()
        {
            Label = "Power",
            Unit = "kWh",
            DailyUse = daily => daily.DailyPowerKwh,
            InStore = stored => stored.PowerKwh,
        },
        [SupplyKind.Fuel] = new()
        {
            Label = "Shuttle fuel",
            Unit = "kg",
            DailyUse = _ => 0,
            InStore = stored => stored.FuelKg,
        },
        [SupplyKind.SuitStock] = new()
        {
            Label = "Suit and tool stock",
            Unit = "kit",
            DailyUse = daily => daily.DailySuitKits,
            InStore = stored => stored.SuitKits,
        },
        [SupplyKind.Medical] = new()
        {
            Label = "Medical",
            Unit = "treatment",
            DailyUse = _ => 0,
            InStore = stored => stored.MedicalTreatments,
        },
    };

    public required string Label { get; init; }

    public required string Unit { get; init; }

    /// <summary>
    /// What a day uses of the need. It is 0 for a need that no day uses up: flights burn fuel and injuries call for
    /// treatment.
    /// </summary>
    public required Func<SurvivalTunables, double> DailyUse { get; init; }

    public required Func<Supplies, double> InStore { get; init; }

    public static SupplyNeed Of(SupplyKind kind) => All[kind];

    /// <summary><paramref name="amount"/> in the need's unit: 4 L, 2,750 kcal, 5 kits.</summary>
    public string Amount(double amount) =>
        Unit is "kit" or "treatment"
            ? Wording.Counted((int)Math.Round(amount), Unit)
            : Wording.Invariant($"{amount:#,0.##} {Unit}");
}

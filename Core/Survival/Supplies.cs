namespace WriteOff.Core.Survival;

/// <summary>The food, water and oxygen the station has in store.</summary>
public sealed record Supplies
{
    public required double FoodKcal { get; init; }

    public required double WaterLitres { get; init; }

    public required double OxygenKg { get; init; }
}

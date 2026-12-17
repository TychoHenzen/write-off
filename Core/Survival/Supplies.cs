namespace WriteOff.Core.Survival;
/// <summary>The food, water, oxygen and shuttle fuel the station has in store.</summary>
public sealed record Supplies
{
    public required double FoodKcal { get; init; }
    public required double WaterLitres { get; init; }
    public required double OxygenKg { get; init; }
    /// <summary>The shuttle's fuel, in kg of reaction mass. The Tender sells it and a flight burns it.</summary>
    public double FuelKg { get; init; }
    /// <summary>These supplies with <paramref name="amount"/> more of <paramref name="kind"/>, in its unit.</summary>
    public Supplies Plus(SupplyKind kind, double amount) =>
        kind switch
        {
            SupplyKind.Food => this with { FoodKcal = FoodKcal + amount },
            SupplyKind.Water => this with { WaterLitres = WaterLitres + amount },
            SupplyKind.Oxygen => this with { OxygenKg = OxygenKg + amount },
            _ => this with { FuelKg = FuelKg + amount },
        };
    /// <summary>These supplies after a flight burned <paramref name="kilograms"/> of fuel. Fuel stops at 0.</summary>
    public Supplies Burned(double kilograms) => this with { FuelKg = Math.Max(0, FuelKg - kilograms) };
}

namespace WriteOff.Core.Survival;

/// <summary>What the station has in store of each need.</summary>
public sealed record Supplies
{
    /// <summary>All the food in store, whatever its grade.</summary>
    public required double FoodKcal { get; init; }

    /// <summary>The part of <see cref="FoodKcal"/> that is fresh food.</summary>
    public double FreshKcal { get; init; }

    /// <summary>The part of <see cref="FoodKcal"/> that is ration bricks. The rest of it is standard packs.</summary>
    public double BrickKcal { get; init; }

    public required double WaterLitres { get; init; }

    public required double OxygenKg { get; init; }

    /// <summary>The shuttle's fuel, in kg of reaction mass. The Tender sells it and a flight burns it.</summary>
    public double FuelKg { get; init; }

    public double PowerKwh { get; init; }

    /// <summary>Suit and tool stock, in kits.</summary>
    public double SuitKits { get; init; }

    /// <summary>Medical supplies, in treatments.</summary>
    public double MedicalTreatments { get; init; }

    /// <summary>The player's health, in points, from 0 to 100.</summary>
    public double Health { get; init; } = 100;

    /// <summary>The grade of the food eaten next: the best in store, so fresh food is eaten first.</summary>
    public FoodGrade NextMeal
    {
        get
        {
            if (FreshKcal > 0)
            {
                return FoodGrade.Fresh;
            }

            return FoodKcal > BrickKcal ? FoodGrade.Standard : FoodGrade.RationBricks;
        }
    }

    /// <summary>
    /// These supplies with <paramref name="amount"/> more of <paramref name="kind"/>, in its unit. Food added this way
    /// is standard packs.
    /// </summary>
    public Supplies Plus(SupplyKind kind, double amount) =>
        kind switch
        {
            SupplyKind.Food => PlusMeals(FoodGrade.Standard, amount),
            SupplyKind.Water => this with { WaterLitres = WaterLitres + amount },
            SupplyKind.Oxygen => this with { OxygenKg = OxygenKg + amount },
            _ => PlusEquipment(kind, amount),
        };

    /// <summary>These supplies with <paramref name="kcal"/> more food of <paramref name="grade"/>.</summary>
    public Supplies PlusMeals(FoodGrade grade, double kcal) =>
        this with
        {
            FoodKcal = FoodKcal + kcal,
            FreshKcal = FreshKcal + (grade == FoodGrade.Fresh ? kcal : 0),
            BrickKcal = BrickKcal + (grade == FoodGrade.RationBricks ? kcal : 0),
        };

    /// <summary>
    /// These supplies with <paramref name="kcal"/> of food in all. When that is less than before, each grade loses the
    /// same share, and when it is more, the food added is standard packs.
    /// </summary>
    public Supplies WithFood(double kcal)
    {
        var kept = FoodKcal > kcal ? kcal / FoodKcal : 1;
        return this with { FoodKcal = kcal, FreshKcal = FreshKcal * kept, BrickKcal = BrickKcal * kept };
    }

    /// <summary>These supplies after a flight burned <paramref name="kilograms"/> of fuel. Fuel stops at 0.</summary>
    public Supplies Burned(double kilograms) => this with { FuelKg = Math.Max(0, FuelKg - kilograms) };

    private Supplies PlusEquipment(SupplyKind kind, double amount) =>
        kind switch
        {
            SupplyKind.Fuel => this with { FuelKg = FuelKg + amount },
            SupplyKind.Power => this with { PowerKwh = PowerKwh + amount },
            SupplyKind.SuitStock => this with { SuitKits = SuitKits + amount },
            _ => this with { MedicalTreatments = MedicalTreatments + amount },
        };
}

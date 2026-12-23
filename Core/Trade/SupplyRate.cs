using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>One option the Tender sells for a need, and what it charges for one pack of it.</summary>
public sealed record SupplyRate
{
    public required SupplyKind Supply { get; init; }

    /// <summary>What the supply screen calls the option.</summary>
    public required string Name { get; init; }

    /// <summary>The grade of the food an option of food holds. Only food has grades.</summary>
    public FoodGrade Grade { get; init; }

    /// <summary>What one pack holds in the need's unit, such as kcal of food or kWh of power.</summary>
    public required double Pack { get; init; }

    /// <summary>What one pack costs, in credits.</summary>
    public required double Price { get; init; }

    /// <summary><paramref name="stored"/> with one pack of this option added.</summary>
    public Supplies AddedTo(Supplies stored) =>
        Supply == SupplyKind.Food ? stored.PlusMeals(Grade, Pack) : stored.Plus(Supply, Pack);
}

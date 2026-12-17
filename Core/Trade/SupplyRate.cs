using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>What the Tender charges for one pack of a supply.</summary>
public sealed record SupplyRate
{
    public required SupplyKind Supply { get; init; }

    /// <summary>What one pack holds in the supply's unit: kcal of food, L of water, kg of oxygen or fuel.</summary>
    public required double Pack { get; init; }

    /// <summary>What one pack costs, in credits.</summary>
    public required double Price { get; init; }
}

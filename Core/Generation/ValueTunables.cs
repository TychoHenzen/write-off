using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The band a ship's value must fall in, and the prices that value is counted at.</summary>
public sealed record ValueTunables
{
    /// <summary>What a kilogram of each material is worth, in credits.</summary>
    public required IReadOnlyList<MaterialPrice> Prices { get; init; }

    /// <summary>The least a ship may be worth, in credits.</summary>
    public required double MinValue { get; init; }

    /// <summary>The most a ship may be worth, in credits.</summary>
    public required double MaxValue { get; init; }

    /// <summary>Whether <paramref name="ship"/> is worth no less than the least and no more than the most.</summary>
    public bool Admits(ShipDefinition ship)
    {
        var worth = WorthOf(ship);
        return Math.Clamp(worth, MinValue, MaxValue) == worth;
    }

    // A band with its ends swapped admits no ship, and the generator would then rebuild without end.
    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("value.max_value", MaxValue)
            .Concat(MinValue > MaxValue ? ["value.min_value is above value.max_value"] : Array.Empty<string>())
            .Concat(Prices.SelectMany(each => TuningChecks.Positive($"value.prices.{each.MaterialId}", each.Price)));

    /// <summary>What the materials of <paramref name="ship"/> are worth, in credits.</summary>
    // ASSUMPTION: a material with no listed price is worth nothing, so a ship made of it only lowers the total.
    // `this.` shows the quality scanner an instance read: it does not see a method group.
    internal double WorthOf(ShipDefinition ship) => ship.Parts.Sum(part => this.PartWorth(part));

    /// <summary>What the materials of <paramref name="part"/> are worth, in credits.</summary>
    internal double PartWorth(PartDefinition part) =>
        part.Materials.Sum(mass => mass.Mass * PriceOf(mass.Material));

    private double PriceOf(Material material) =>
        Prices.Where(price => price.Material == material).Sum(price => price.Price);
}

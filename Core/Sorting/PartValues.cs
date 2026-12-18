using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What a part is worth: what it pays as scrap, and what the parts rack pays for it whole.</summary>
/// <param name="Rack">What the parts rack takes.</param>
/// <param name="Prices">What a part's materials pay, and the multiple that a whole part pays.</param>
public sealed record PartValues(RackRule Rack, PriceList Prices)
{
    /// <summary>
    /// What the parts rack pays for <paramref name="part"/> whole, in credits: its scrap value times the part
    /// multiplier, lowered by its condition.
    /// </summary>
    public double Whole(Part part) => Prices.PartMultiplier * Scrap(part) * part.Condition;

    /// <summary>
    /// The tool panel's line on <paramref name="part"/>. A part of a kind the rack takes shows its part value and its
    /// scrap value, and any other part its scrap value alone.
    /// </summary>
    public string Line(Part part)
    {
        var scrap = Wording.Credits(Scrap(part));
        if (!Rack.Takes(part))
        {
            return $"Scrap value {scrap}";
        }

        var whole = RackRule.IsScorched(part)
            ? "none, scorched by the lance"
            : Wording.Invariant($"{Wording.Credits(Whole(part))} at {part.Condition * 100:0}% condition");
        return $"Part value {whole}, scrap value {scrap}";
    }

    // Slag and held fluid add nothing, because only a material pays, each at its grade A price less what tearing took.
    private double Scrap(Part part) => Prices.ScrapOf(part.Composition, part.TearDamage);
}

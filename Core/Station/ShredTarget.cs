using System.Text.Json.Serialization;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.Core.Station;

/// <summary>One target the shredder recovers from the scrap in its hopper, and how clean it leaves it.</summary>
public sealed record ShredTarget
{
    /// <summary>The id of the target, which names its bin, such as <c>ferrous</c>.</summary>
    [JsonPropertyName("material")]
    public required string MaterialId { get; init; }

    /// <summary>The share of the target's mass in the hopper that the shredder recovers, from 0 to 1.</summary>
    public required double Recovery { get; init; }

    /// <summary>
    /// The share of the target's bin load that is fines, which come off the shredder's own wear and the coatings of
    /// the scrap and are never the target, from 0 to under 1. So the target's purity is at most 1 less this.
    /// </summary>
    public required double Fines { get; init; }

    /// <summary>What this target's bin gets from <paramref name="hopper"/>.</summary>
    public ShreddedBin Recover(IReadOnlyList<Piece> hopper)
    {
        var metal = this.Recovery * hopper.Sum(piece => piece.Assay.MassOf(new Material(this.MaterialId)));
        return new ShreddedBin(this.MaterialId, new ShreddedLot(metal, metal * this.Fines / (1 - this.Fines)));
    }
}

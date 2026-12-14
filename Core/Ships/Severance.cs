using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// A joint cut out of the ship: the ship after the cut, the joint, and the split, if that was the last joint between
/// its two parts.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed)
    : ShipChange(Graph, PieceSplit.Between(Graph, Severed.A, Severed.B))
{
    // ASSUMPTION: only the fluid "fuel" ignites; the other fluids in Data/sorting.json do not.
    private static readonly Fluid Fuel = new("fuel");

    /// <summary>Whether the cut was live: a part the joint held still has fuel in it, so it ignites.</summary>
    public bool Ignited => new[] { Severed.A, Severed.B }
        .Any(id => Graph.Part(id).Fluids.Any(held => held.Fluid == Fuel));

    /// <summary>Whether the cut let a room out: a part the joint held borders a space that holds its air.</summary>
    public bool BlewOut => new[] { Severed.A, Severed.B }.Any(id => Graph.Part(id).Pressurised.Count > 0);
}

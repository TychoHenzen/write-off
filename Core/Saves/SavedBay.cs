using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.Core.Saves;

/// <summary>The breaking bay: the wreck as its seed and what changed, the pieces loose in it, and the tanks.</summary>
public sealed record SavedBay
{
    public required SavedShip Ship { get; init; }

    /// <summary>The seed the next hauler docked by key comes from.</summary>
    public required int NextSeed { get; init; }

    public required ShipRecord Changes { get; init; }

    /// <summary>The parts still on the wreck in the jaws. Empty while the jaws hold none.</summary>
    public required IReadOnlyList<PartId> Clamped { get; init; }

    public required IReadOnlyList<SavedPiece> Pieces { get; init; }

    /// <summary>The parts that hits in tow left flattened.</summary>
    public required IReadOnlyList<SavedFlat> Flattened { get; init; }

    public required IReadOnlyList<FluidMass> Tanks { get; init; }

    /// <summary>What the shredder sent to the bins. A save from before the shredder holds none.</summary>
    public IReadOnlyList<ShreddedBin> Shredded { get; init; } = [];
}

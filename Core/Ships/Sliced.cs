namespace WriteOff.Core.Ships;

/// <summary>
/// A plate sliced in two: the ship after the slice, the half that kept the plate's id, and the new offcut. The two
/// halves share no joint, so the split says whether either now floats free.
/// </summary>
public sealed record Sliced(StructureGraph Graph, PartId Part, PartId Offcut)
    : ShipChange(Graph, PieceSplit.Between(Graph, Part, Offcut));

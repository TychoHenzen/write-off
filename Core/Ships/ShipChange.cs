namespace WriteOff.Core.Ships;

/// <summary>
/// What a tool did to the ship: the ship after it, and the split, if a piece came apart. A <see cref="Severance"/>
/// cuts a joint, a <see cref="Sliced"/> cuts a plate in two, and a <see cref="Drained"/> empties a part's fluids.
/// </summary>
public abstract record ShipChange(StructureGraph Graph, PieceSplit? Split);

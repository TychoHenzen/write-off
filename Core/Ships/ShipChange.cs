namespace WriteOff.Core.Ships;

/// <summary>What a tool did to the ship: the ship after it, and the split, if a piece came apart.</summary>
public abstract record ShipChange(StructureGraph Graph, PieceSplit? Split);

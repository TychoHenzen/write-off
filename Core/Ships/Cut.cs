namespace WriteOff.Core.Ships;

/// <summary>
/// What a cut did: the ship after it, and the split, if a piece came apart. A <see cref="Severance"/> cuts a joint;
/// a <see cref="Sliced"/> cuts a plate in two.
/// </summary>
public abstract record Cut(StructureGraph Graph, PieceSplit? Split);

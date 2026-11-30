namespace WriteOff.Core.Ships;

/// <summary>
/// What cutting one joint did: the ship after the cut, the joint, and the split, if the piece came apart.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed, PieceSplit? Split);

namespace WriteOff.Core.Ships;

/// <summary>
/// What cutting one joint did: the ship after the cut, the joint, and the split, if the piece came apart.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed, PieceSplit? Split);

/// <summary>
/// The two halves of a piece that came apart. <see cref="Staying"/> keeps the piece's body; <see cref="Leaving"/>
/// gets a body of its own. Both list part ids in order.
/// </summary>
public sealed record PieceSplit(IReadOnlyList<PartId> Staying, IReadOnlyList<PartId> Leaving);

namespace WriteOff.Core.Ships;

/// <summary>
/// The two halves of a piece that came apart. <see cref="Staying"/> keeps the piece's body; <see cref="Leaving"/>
/// gets a body of its own. Both list part ids in order.
/// </summary>
public sealed record PieceSplit(IReadOnlyList<PartId> Staying, IReadOnlyList<PartId> Leaving);

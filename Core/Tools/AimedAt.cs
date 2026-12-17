using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>What the crosshair is on: the part it hits, and the piece that part belongs to.</summary>
public sealed record AimedAt(Part Part, Piece Piece);

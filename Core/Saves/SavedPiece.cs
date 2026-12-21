using WriteOff.Core.Ships;

namespace WriteOff.Core.Saves;

/// <summary>A loose piece: the parts that hold together, and where its body is and how it moves.</summary>
public sealed record SavedPiece
{
    public required IReadOnlyList<PartId> Parts { get; init; }

    public required SavedBody Body { get; init; }
}

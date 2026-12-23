using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What a bin holds: the pieces in its box, and the clean material the strip bench sent it.</summary>
public sealed record BinContents
{
    public required IReadOnlyList<Piece> Pieces { get; init; }

    /// <summary>The clean material the strip bench sent to the bin, in kg.</summary>
    public double Stripped { get; init; }

    /// <summary>What the shredder sent to the bin: the recovered metal, and the fines that ride along.</summary>
    public ShreddedLot Shredded { get; init; }

    public bool IsEmpty => Pieces.Count == 0 && Stripped <= 0 && Shredded.Total <= 0;
}

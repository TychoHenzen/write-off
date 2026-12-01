using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The part on the strip bench, and how long the bench has worked on it.</summary>
public sealed record BenchWork
{
    /// <summary>The piece being stripped: one part on its own.</summary>
    public required Piece Piece { get; init; }

    /// <summary>How long the bench has worked on it, in seconds.</summary>
    public required float Seconds { get; init; }

    /// <summary>How long stripping it takes, in seconds.</summary>
    public required float Needed { get; init; }

    public PartId Part => Piece.Parts[0].Id;

    /// <summary>How far along the stripping is, from 0 to 1.</summary>
    public float Fraction => MathF.Min(1, Seconds / Needed);

    public bool Done => Seconds >= Needed;
}

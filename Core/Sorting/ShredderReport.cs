using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What the shredder's hopper holds. Nothing in it sells until a night the shredder runs sorts it.</summary>
public sealed record ShredderReport : DropReport
{
    public required int Count { get; init; }

    /// <summary>Everything in the hopper, in kg.</summary>
    public required double Mass { get; init; }

    public override string Text => string.Join('\n', Lines());

    /// <summary>The report on <paramref name="pieces"/>, those in the hopper at <paramref name="point"/>.</summary>
    public static ShredderReport Of(DropPoint point, IReadOnlyList<Piece> pieces) =>
        new() { Point = point, Count = pieces.Count, Mass = pieces.Sum(piece => piece.Mass) };

    private IEnumerable<string> Lines()
    {
        yield return Point.Title;
        yield return Count == 0
            ? "Hopper: empty"
            : Wording.Invariant($"Hopper: {Wording.Counted(Count, "piece")}, {Mass:0} kg");
    }
}

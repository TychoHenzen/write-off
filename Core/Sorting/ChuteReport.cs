using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What the mixed chute holds. It takes anything, and all of it pays as mixed scrap.</summary>
public sealed record ChuteReport : DropReport
{
    public required int Count { get; init; }

    /// <summary>Everything in the chute, in kg.</summary>
    public required double Mass { get; init; }

    public override string Text =>
        Count == 0 ? $"{Point.Title}\n{Empty}"
        : Wording.Invariant($"{Point.Title}\n{Wording.Counted(Count, "piece")}, {Mass:0} kg, pays as mixed scrap");

    public override string? Vacant => Count == 0 ? Empty : null;

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the chute at <paramref name="point"/>.</summary>
    public static ChuteReport Of(DropPoint point, IReadOnlyList<Piece> pieces) =>
        new ChuteReport { Point = point, Count = pieces.Count, Mass = pieces.Sum(piece => piece.Mass) };
}

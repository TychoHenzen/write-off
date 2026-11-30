using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What a bin holds: how much, its purity and grade, and the piece dragging the grade down most.</summary>
public sealed record BinReport : DropReport
{
    public required int Count { get; init; }

    /// <summary>Everything in the bin, in kg.</summary>
    public required double Mass { get; init; }

    /// <summary>The bin's purity and grade, or null while it is empty.</summary>
    public BinGrade? Graded { get; init; }

    /// <summary>The name of the piece whose removal would raise the purity most, or null when none would.</summary>
    public string? Worst { get; init; }

    public override string Text => string.Join('\n', Lines());

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the bin at <paramref name="point"/>.</summary>
    public static BinReport Of(DropPoint point, IReadOnlyList<Piece> pieces, GradeScale grades)
    {
        if (pieces.Count == 0)
        {
            return new BinReport { Point = point, Count = 0, Mass = 0 };
        }

        var load = new BinLoad(pieces, point.Material);
        return new BinReport
        {
            Point = point,
            Count = pieces.Count,
            Mass = load.Total,
            Graded = new BinGrade(load.Purity, grades.GradeOf(load.Purity)),
            Worst = load.Worst()?.Name,
        };
    }

    private IEnumerable<string> Lines()
    {
        yield return Point.Title;
        if (Graded is not { } graded)
        {
            yield return "Empty";
            yield break;
        }

        yield return Wording.Invariant($"{Wording.Counted(Count, "piece")}, {Mass:0} kg");
        yield return Wording.Invariant($"{graded.Purity * 100:0.#}% {Point.Material.Name}, {Wording.Of(graded.Grade)}");
        if (Worst is not null)
        {
            yield return $"Dragging it down: {Worst}";
        }
    }
}

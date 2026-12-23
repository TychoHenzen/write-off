using WriteOff.Core.Readouts;

namespace WriteOff.Core.Sorting;

/// <summary>What a bin holds: how much, its purity and grade, and the piece dragging the grade down most.</summary>
public sealed record BinReport : DropReport
{
    public required int Count { get; init; }

    /// <summary>Everything in the bin, in kg, stripped material included.</summary>
    public required double Mass { get; init; }

    /// <summary>The clean material the strip bench sent to the bin, in kg.</summary>
    public double Stripped { get; init; }

    /// <summary>What the shredder sent to the bin, fines included, in kg.</summary>
    public ShreddedLot Shredded { get; init; }

    /// <summary>The bin's purity and grade, or null while it is empty.</summary>
    public BinGrade? Graded { get; init; }

    /// <summary>The name of the piece whose removal would raise the purity most, or null when none would.</summary>
    public string? Worst { get; init; }

    /// <summary>What the bin's whole mass would sell for at its grade, in credits. 0 while it is empty.</summary>
    public double Worth { get; init; }

    public override string Text => string.Join('\n', Lines());

    public override string? Vacant => Graded is null ? Empty : null;

    /// <summary>The report on <paramref name="contents"/>, what the bin at <paramref name="point"/> holds.</summary>
    public static BinReport Of(DropPoint point, BinContents contents, BinTerms terms)
    {
        if (contents.IsEmpty)
        {
            return new BinReport { Point = point, Count = 0, Mass = 0 };
        }

        var load = new BinLoad(contents, point.Material);
        var graded = new BinGrade(load.Purity, terms.Grades.GradeOf(load.Purity));
        return new BinReport
        {
            Point = point,
            Count = contents.Pieces.Count,
            Mass = load.Total,
            Stripped = contents.Stripped,
            Shredded = contents.Shredded,
            Graded = graded,
            Worst = load.Worst()?.Name,
            Worth = terms.Prices.BinWorth(point.Material, graded.Grade, load.Total - load.Torn(terms.Prices)),
        };
    }

    private IEnumerable<string> Lines()
    {
        yield return Point.Title;
        if (Graded is not { } graded)
        {
            yield return Empty;
            yield break;
        }

        foreach (var line in Held())
        {
            yield return line;
        }

        yield return Wording.Invariant($"{graded.Purity * 100:0.#}% {Point.Material.Name}, {Wording.Of(graded.Grade)}");
        yield return Wording.Worth(Worth);
        if (Worst is not null)
        {
            yield return $"Dragging it down: {Worst}";
        }
    }

    // What the bin holds besides its grade: its pieces, and what the strip bench and the shredder sent it.
    private IEnumerable<string> Held()
    {
        if (Count > 0)
        {
            var pieces = Mass - Stripped - Shredded.Total;
            yield return Wording.Invariant($"{Wording.Counted(Count, "piece")}, {pieces:0} kg");
        }

        if (Stripped > 0)
        {
            yield return Wording.Invariant($"{Stripped:0} kg stripped");
        }

        if (Shredded.Total > 0)
        {
            yield return Wording.Invariant($"{Shredded.Total:0} kg shredded");
        }
    }
}

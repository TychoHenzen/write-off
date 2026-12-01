using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What the strip bench is doing: the part it strips, and a line on each other piece in its box.</summary>
public sealed record BenchReport : DropReport
{
    /// <summary>The part being stripped, or null while the bench is idle.</summary>
    public BenchWork? Work { get; init; }

    /// <summary>
    /// A line on each other piece in the box, in name order: why the bench will not strip it, or that it waits.
    /// </summary>
    public required IReadOnlyList<string> Others { get; init; }

    public override string Text
    {
        get
        {
            string[] working =
                Work is null ? [] : [Wording.Invariant($"Stripping {Work.Piece.Name}: {Work.Fraction:0%}")];
            return string.Join('\n', working.Concat(Others).DefaultIfEmpty("Empty").Prepend(Point.Title));
        }
    }

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the box at <paramref name="point"/>.</summary>
    public static BenchReport Of(DropPoint point, IReadOnlyList<Piece> pieces, StripBench bench)
    {
        var work = bench.Work;
        var others = pieces.Where(piece => piece.Parts.All(part => part.Id != work?.Part))
            .OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .Select(piece => StripBench.Refusal(piece) ?? $"{piece.Name} waits its turn");
        return new BenchReport { Point = point, Work = work, Others = others.ToList() };
    }
}

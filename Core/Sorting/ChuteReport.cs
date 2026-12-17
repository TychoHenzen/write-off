using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What the mixed chute holds. It takes anything, and all of it pays as mixed scrap.</summary>
public sealed record ChuteReport : DropReport
{
    public required int Count { get; init; }

    /// <summary>Everything in the chute, in kg.</summary>
    public required double Mass { get; init; }

    /// <summary>What the chute's whole mass would sell for as mixed scrap, in credits.</summary>
    public required double Worth { get; init; }

    public override string Text => string.Join('\n', Lines());

    public override string? Vacant => Count == 0 ? Empty : null;

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the chute at <paramref name="point"/>.</summary>
    public static ChuteReport Of(DropPoint point, IReadOnlyList<Piece> pieces, PriceList prices)
    {
        var mass = pieces.Sum(piece => piece.Mass);
        return new ChuteReport { Point = point, Count = pieces.Count, Mass = mass, Worth = prices.ScrapWorth(mass) };
    }

    private IEnumerable<string> Lines()
    {
        yield return Point.Title;
        if (Count == 0)
        {
            yield return Empty;
            yield break;
        }

        yield return Wording.Invariant($"{Wording.Counted(Count, "piece")}, {Mass:0} kg, pays as mixed scrap");
        yield return Wording.Worth(Worth);
    }
}

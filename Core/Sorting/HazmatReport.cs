using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The reactor cores in the hazmat locker and what its two buyers offer for them.</summary>
public sealed record HazmatReport : DropReport
{
    /// <summary>The reactor cores the locker takes, in name order.</summary>
    public required IReadOnlyList<Piece> Cores { get; init; }

    /// <summary>A line on each other piece, which the locker refuses.</summary>
    public required IReadOnlyList<string> Others { get; init; }

    /// <summary>The offers the licensed handler and broker make.</summary>
    public required HazmatTerms Terms { get; init; }

    public override string Text => string.Join('\n', Lines().Concat(Others).Prepend(Point.Title));

    public override string? Vacant => Cores.Count == 0 && Others.Count == 0 ? Empty : null;

    /// <summary>The lots the licensed handler buys for its bounty, one per core.</summary>
    public IEnumerable<StockLot> Lots => Cores.Select(Terms.LotOf);

    /// <summary>The lots <paramref name="buyer"/> buys, one per core.</summary>
    public IEnumerable<StockLot> LotsFor(HazmatBuyer buyer) => Cores.Select(core => Terms.LotOf(core, buyer));

    /// <summary>Whether <paramref name="piece"/> is a reactor core pulled out on its own.</summary>
    public static bool Takes(Piece piece) => piece.Parts.Count == 1 && piece.Parts[0].Look == "reactor-core";

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the locker.</summary>
    public static HazmatReport Of(DropPoint point, IReadOnlyList<Piece> pieces, HazmatTerms? terms) => new()
    {
        Point = point,
        Cores = [.. pieces.Where(Takes).OrderBy(piece => piece.Name, StringComparer.Ordinal)],
        Others = [.. pieces.Where(piece => !Takes(piece)).OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .Select(piece => $"{piece.Name} is not a reactor core, so the locker refuses it")],
        Terms = terms ?? throw new InvalidOperationException("Hazmat terms are required for a hazmat locker."),
    };

    private IEnumerable<string> Lines() => Cores.Count == 0
        ? ["Reactor cores only"]
        : Cores.SelectMany(Lines);

    private IEnumerable<string> Lines(Piece core)
    {
        yield return $"{core.Name}: reactor core";
        yield return $"licensed handler offers a bounty of {Wording.Credits(Terms.HandlerBountyCredits)}";
        yield return $"broker offers {Wording.Credits(Terms.BrokerOffer)}";
        yield return "no questions asked";
    }
}

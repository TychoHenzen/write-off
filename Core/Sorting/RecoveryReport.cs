using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// What lies in the recovery bay: the crew remains that wait for the Reserve office, each with the name its tape
/// gives it and what the office pays, and a line on each other piece, which the bay refuses.
/// </summary>
public sealed record RecoveryReport : DropReport
{
    private const string Hint = "Crew remains only. Move them slowly, never cut or strike them";

    /// <summary>The remains in the bay, each on its own, in name order.</summary>
    public required IReadOnlyList<Piece> Taken { get; init; }

    /// <summary>A line on each other piece in the box, in name order, which says why the bay refuses it.</summary>
    public required IReadOnlyList<string> Others { get; init; }

    /// <summary>What the bay pays for remains and for returning a crew member with care.</summary>
    public required RecoveryRule Rule { get; init; }

    public override string Text => string.Join('\n', Lines().Concat(Others).Prepend(Point.Title));

    public override string? Vacant => Taken.Count == 0 && Others.Count == 0 ? Empty : null;

    /// <summary>The lots the Reserve office buys on the next call, one for each crew member in the bay.</summary>
    public IEnumerable<StockLot> Lots => Taken.Select(Rule.LotOf);

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the box at <paramref name="point"/>.</summary>
    public static RecoveryReport Of(DropPoint point, IReadOnlyList<Piece> pieces, RecoveryRule rule) =>
        new()
        {
            Point = point,
            Taken = [.. pieces.Where(Remains.Alone).OrderBy(piece => piece.Name, StringComparer.Ordinal)],
            Others = [.. pieces.Where(piece => !Remains.Alone(piece))
                .OrderBy(piece => piece.Name, StringComparer.Ordinal)
                .Select(Refusal)],
            Rule = rule,
        };

    private static string Refusal(Piece piece) =>
        Remains.In(piece) ? PieceChecks.Joined(piece)! : $"{piece.Name} is not crew remains, so the bay refuses it";

    private IEnumerable<string> Lines() => Vacant is { } empty ? [empty, Hint] : Taken.Select(Line);

    private string Line(Piece piece)
    {
        var name = RecoveryRule.NameOf(piece);
        var handling = RecoveryRule.Roughness(piece) == 0 ? "handled with care" : "handled roughly";
        var who = name is null ? $"{piece.Name}: no name tape, {handling}" : $"{name}: identified, {handling}";
        var bonus = Rule.Bonus(piece) > 0 ? $" and a bonus of {Wording.Credits(Rule.Bonus(piece))}" : string.Empty;
        return $"{who}. The Reserve office pays {Wording.Credits(Rule.Fee(piece))}{bonus}";
    }
}

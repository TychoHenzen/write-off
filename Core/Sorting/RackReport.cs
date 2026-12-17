using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What the parts rack holds: the parts it takes, and why it refuses the rest.</summary>
public sealed record RackReport : DropReport
{
    /// <summary>The names of the parts the rack takes, in name order.</summary>
    public required IReadOnlyList<string> Taken { get; init; }

    /// <summary>The mass of the parts the rack takes, in kg.</summary>
    public double TakenMass { get; init; }

    /// <summary>Why the rack refuses each other piece, in name order.</summary>
    public required IReadOnlyList<string> Refused { get; init; }

    /// <summary>What the parts the rack takes would sell for whole, in credits. 0 while it takes none.</summary>
    public double Worth { get; init; }

    public override string Text => string.Join('\n', Lines());

    public override string? Vacant => Taken.Count == 0 ? NoParts : null;

    private const string NoParts = "No parts";

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the rack at <paramref name="point"/>.</summary>
    public static RackReport Of(DropPoint point, IReadOnlyList<Piece> pieces, PartValues values)
    {
        var rule = values.Rack;
        var named = pieces.OrderBy(piece => piece.Name, StringComparer.Ordinal).ToList();
        var taken = named.Where(piece => rule.Refusal(piece) is null).ToList();
        return new RackReport
        {
            Point = point,
            Taken = taken.Select(piece => piece.Name).ToList(),
            TakenMass = taken.Sum(piece => piece.Mass),
            Refused = named.Select(rule.Refusal).OfType<string>().ToList(),
            Worth = taken.Sum(piece => values.Whole(piece.Parts[0])),
        };
    }

    private IEnumerable<string> Lines()
    {
        IEnumerable<string> held = Taken.Count == 0
            ? [NoParts]
            : [$"{Wording.Counted(Taken.Count, "part")}: {string.Join(", ", Taken)}", Wording.Worth(Worth)];
        return [Point.Title, .. held, .. Refused.Select(refusal => $"Refused: {refusal}")];
    }
}

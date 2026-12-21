using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// What lies on the workshop bench: a battery bank that can be installed, or a line on each other piece in its box.
/// </summary>
public sealed record WorkshopReport : DropReport
{
    // The look, or for a hand-built part with none the id, that draws a part as a battery bank.
    private const string BatteryBank = "battery-bank";

    /// <summary>The loose battery bank that can be installed, or null when none lies on the bench.</summary>
    public required Piece? Ready { get; init; }

    /// <summary>A line on each other piece in the box, in name order, which says why it cannot be installed.</summary>
    public required IReadOnlyList<string> Others { get; init; }

    /// <summary>The key that installs, as the sign names it.</summary>
    public required string UseKey { get; init; }

    public override string Text => string.Join('\n', Lines().Concat(Others).Prepend(Point.Title));

    /// <summary>Whether <paramref name="piece"/> is a battery bank pulled out on its own.</summary>
    public static bool Takes(Piece piece) => piece.Parts.Count == 1 && IsBatteryBank(piece.Parts[0]);

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the box at <paramref name="point"/>.</summary>
    public static WorkshopReport Of(DropPoint point, IReadOnlyList<Piece> pieces, string useKey)
    {
        var ready = pieces.Where(Takes).OrderBy(piece => piece.Name, StringComparer.Ordinal).FirstOrDefault();
        var others = pieces.Where(piece => piece != ready)
            .OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .Select(Refusal);
        return new WorkshopReport { Point = point, Ready = ready, Others = others.ToList(), UseKey = useKey };
    }

    private static bool IsBatteryBank(Part part) =>
        (part.Look.Length > 0 ? part.Look : part.Id.Value) == BatteryBank;

    private static string Refusal(Piece piece)
    {
        if (Takes(piece))
        {
            return $"{piece.Name} waits its turn";
        }

        return piece.Parts.Any(IsBatteryBank)
            ? $"{piece.Name}: the battery bank is still joined to other parts"
            : $"{piece.Name}: nothing to install";
    }

    private IEnumerable<string> Lines()
    {
        if (Ready is { } bank)
        {
            yield return $"{bank.Name} ready to install";
            yield return $"Aim at the bench and press {UseKey}";
            yield break;
        }

        if (Others.Count == 0)
        {
            yield return "Set a battery bank here to install it";
        }
    }
}

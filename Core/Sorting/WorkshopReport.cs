using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// What lies on the workshop bench: a battery bank that can be installed, the data cores the broker waits for, or a
/// line on each other piece in its box.
/// </summary>
public sealed record WorkshopReport : DropReport
{
    /// <summary>The loose battery bank that can be installed, or null when none lies on the bench.</summary>
    public required Piece? Ready { get; init; }

    /// <summary>The data cores on the bench, in name order, which the broker buys. None without a broker.</summary>
    public IReadOnlyList<Piece> Cores { get; init; } = [];

    /// <summary>A line on each other piece in the box, in name order, which says why it cannot be installed.</summary>
    public required IReadOnlyList<string> Others { get; init; }

    /// <summary>The bench's keys and its broker.</summary>
    public required WorkshopDesk Desk { get; init; }

    public override string Text => string.Join('\n', Lines().Concat(Others).Prepend(Point.Title));

    /// <summary>The lots the broker buys on the next call, one for each data core on the bench.</summary>
    public IEnumerable<StockLot> Lots => Cores.Select(core => Desk.Broker!.LotOf(core));

    /// <summary>Whether <paramref name="piece"/> is a battery bank pulled out on its own.</summary>
    public static bool Takes(Piece piece) => piece.Parts.Count == 1 && Computers.IsPowerCell(piece.Parts[0]);

    /// <summary>The report on <paramref name="pieces"/>, the pieces in the box at <paramref name="point"/>.</summary>
    public static WorkshopReport Of(DropPoint point, IReadOnlyList<Piece> pieces, WorkshopDesk desk)
    {
        var ready = pieces.Where(Takes).OrderBy(piece => piece.Name, StringComparer.Ordinal).FirstOrDefault();
        var cores = pieces.Where(piece => desk.Broker is not null && BrokerDesk.Takes(piece))
            .OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .ToList();
        var others = pieces.Where(piece => piece != ready && !cores.Contains(piece))
            .OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .Select(Refusal);
        return new WorkshopReport
        {
            Point = point,
            Ready = ready,
            Cores = cores,
            Others = others.ToList(),
            Desk = desk,
        };
    }

    private static string Refusal(Piece piece)
    {
        if (Takes(piece))
        {
            return $"{piece.Name} waits its turn";
        }

        return piece.Parts.Any(Computers.IsPowerCell)
            ? $"{piece.Name}: the battery bank is still joined to other parts"
            : $"{piece.Name}: nothing to install";
    }

    private IEnumerable<string> Lines()
    {
        if (Ready is { } bank)
        {
            yield return $"{bank.Name} ready to install";
            yield return $"Aim at the bench and press {Desk.UseKey}";
        }

        foreach (var line in Cores.Count == 0 ? [] : BrokerDesk.Lines(Cores, Desk, Desk.Broker!))
        {
            yield return line;
        }

        if (Ready is null && Cores.Count == 0 && Others.Count == 0)
        {
            yield return "Set a battery bank here to install it";
        }
    }
}

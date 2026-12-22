using WriteOff.Core.Readouts;
namespace WriteOff.Core.Sorting;
/// <summary>
/// The sorted stock the station holds until the Tender calls: one lot for each channel and grade, and one lot for each
/// part cut off in the field.
/// </summary>
public sealed record Stockroom
{
    /// <summary>No stock.</summary>
    public static Stockroom Empty { get; } = new() { Lots = [] };
    /// <summary>The lots, in channel order and then grade order. No lot is empty.</summary>
    public required IReadOnlyList<StockLot> Lots { get; init; }
    public bool IsEmpty => Lots.Count == 0;

    /// <summary>The lines a drop point's sign adds for the stock stored in the channel the point takes.</summary>
    public IEnumerable<string> LinesAt(DropPoint point)
    {
        var here = Lots.Where(lot => lot.Channel == ReportStock.ChannelOf(point)).ToList();
        var parts = here.Where(lot => lot.Part is not null).ToList();
        var lines = here.Where(lot => lot.Part is null)
            .Select(lot => Wording.Invariant($"In store: {lot.Kilograms:#,0.#} kg{Graded(lot)}"));
        return parts.Count == 0 ? lines : lines.Append(Parts(parts));
    }

    /// <summary>These lots and <paramref name="more"/>, the lots of one channel and grade added together.</summary>
    public Stockroom Plus(IEnumerable<StockLot> more)
    {
        var all = Lots.Concat(more).Where(lot => lot.Kilograms > 0).ToList();
        var merged = all.Where(lot => lot.Part is null)
            .GroupBy(lot => (lot.Channel, lot.Grade))
            .Select(each => new StockLot(each.Key.Channel, each.Key.Grade, each.Sum(lot => lot.Kilograms)));
        return new Stockroom
        {
            Lots = [.. merged.Concat(all.Where(lot => lot.Part is not null))
                .OrderBy(lot => lot.Channel, StringComparer.Ordinal)
                .ThenBy(lot => lot.Grade)],
        };
    }

    /// <summary>Whether one lot, a part excepted, holds all that <paramref name="asked"/> asks for.</summary>
    public bool Holds(StockLot asked) => Lots.Any(lot => Matches(lot, asked) && lot.Kilograms >= asked.Kilograms);

    /// <summary>This stock less <paramref name="taken"/>, which one of its lots must hold.</summary>
    public Stockroom Without(StockLot taken) =>
        new()
        {
            Lots = [.. Lots.Select(lot => Less(lot, taken)).Where(lot => lot.Kilograms > 0)],
        };

    // The lot with the kilograms taken off it, when it is the lot taken from.
    private static StockLot Less(StockLot lot, StockLot taken) =>
        Matches(lot, taken) ? lot with { Kilograms = lot.Kilograms - taken.Kilograms } : lot;

    private static bool Matches(StockLot lot, StockLot other) =>
        lot.Part is null && lot.Channel == other.Channel && lot.Grade == other.Grade;

    private static string Graded(StockLot lot) => lot.Grade is { } grade ? $", {Wording.Of(grade)}" : "";

    private static string Parts(IReadOnlyList<StockLot> parts)
    {
        var counted = Wording.Counted(parts.Count, "part");
        var kilograms = parts.Sum(lot => lot.Kilograms);
        var names = string.Join(", ", parts.Select(lot => lot.Part));
        return Wording.Invariant($"In store: {counted}, {kilograms:#,0.#} kg: {names}");
    }
}

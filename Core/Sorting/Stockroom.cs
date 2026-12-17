namespace WriteOff.Core.Sorting;
/// <summary>The sorted stock the station holds until the Tender calls: one lot for each channel and grade.</summary>
public sealed record Stockroom
{
    /// <summary>No stock.</summary>
    public static Stockroom Empty { get; } = new() { Lots = [] };
    /// <summary>The lots, in channel order and then grade order. No lot is empty.</summary>
    public required IReadOnlyList<StockLot> Lots { get; init; }
    public bool IsEmpty => Lots.Count == 0;
    /// <summary>These lots and <paramref name="more"/>, the lots of one channel and grade added together.</summary>
    public Stockroom Plus(IEnumerable<StockLot> more) =>
        new()
        {
            Lots = [.. Lots.Concat(more)
                .Where(lot => lot.Kilograms > 0)
                .GroupBy(lot => (lot.Channel, lot.Grade))
                .Select(each => new StockLot(each.Key.Channel, each.Key.Grade, each.Sum(lot => lot.Kilograms)))
                .OrderBy(lot => lot.Channel, StringComparer.Ordinal)
                .ThenBy(lot => lot.Grade)],
        };
}

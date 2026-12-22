using WriteOff.Core.Sorting;

namespace WriteOff.Core.Trade;

/// <summary>
/// What selling a great deal to one buyer does to its price: each call's sale takes a share off the price of its
/// channel, in proportion to the kilograms, and the price climbs back in a straight line over the recovery days.
/// </summary>
public sealed class Market(MarketTunables tunables)
{
    /// <summary>The share of its price <paramref name="channel"/> pays on <paramref name="day"/>.</summary>
    /// <param name="channel">The channel of sorted stock.</param>
    /// <param name="day">The day of the price.</param>
    /// <param name="sales">The calls' sales so far.</param>
    public double Share(string channel, int day, IEnumerable<StreamSale> sales)
    {
        var depressed = sales.Where(sale => sale.Channel == channel).Sum(sale => Depression(sale, day));
        return Math.Max(tunables.FloorShare, 1 - depressed);
    }

    /// <summary>
    /// The <paramref name="sales"/> that still weigh on prices on <paramref name="day"/>, with the stock
    /// <paramref name="sold"/> in that day's call added, the lots of a channel together.
    /// </summary>
    public IReadOnlyList<StreamSale> Recorded(IEnumerable<StreamSale> sales, int day, IEnumerable<StockLot> sold) =>
    [
        .. sales.Where(sale => day - sale.Day < tunables.RecoveryDays),
        .. sold.GroupBy(lot => lot.Channel).Select(lots => Sale(lots, day)),
    ];

    private static StreamSale Sale(IGrouping<string, StockLot> lots, int day) =>
        new(lots.Key, day, lots.Sum(lot => lot.Kilograms));

    private double Depression(StreamSale sale, int day)
    {
        var left = 1 - ((double)(day - sale.Day) / tunables.RecoveryDays);
        return Math.Clamp(left, 0, 1) * tunables.FloodDrop * sale.Kilograms / tunables.FloodKilograms;
    }
}

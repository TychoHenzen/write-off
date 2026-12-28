using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;

namespace WriteOff.Game.Bay;

/// <summary>
/// The Tender's counter in the bay: it sells the sorted stock, in the bins and in store, and buys supplies, as
/// <see cref="Tender"/> rules, and puts what changed into the station's stores and the bay's bins.
/// </summary>
public sealed class TenderDesk(StationStores stores, Tender tender, DayPages pages)
{
    /// <summary>Whether the Tender calls today.</summary>
    public bool Calls => tender.Calls(stores.Today.Number);

    /// <summary>What the Tender's absence today comes to, for the notice.</summary>
    public string Away() => tender.Away(stores.Today);

    /// <summary>Sells all the sorted stock for credits, and gives the notice of it.</summary>
    public string Sell(HazmatBuyer buyer)
    {
        var today = stores.Today;
        if (!Calls)
        {
            return tender.Sell(today, ReportStock.Of(stores.Bay.Drops.Reports), pages.Board(today)).Notice;
        }

        var stock = today.Stock.Plus(ReportStock.Of(stores.Bay.Drops.Reports));
        var saleStock = tender.HazmatForBuyer(stock, buyer);
        var sale = tender.Sell(today with { Stock = Stockroom.Empty }, saleStock.Lots, pages.Board(today));
        if (sale.Day != today)
        {
            stores.Track(sale.Day);
            stores.Bay.Berth.Fitting.EmptyStock();
        }

        return sale.Notice;
    }

    /// <summary>Builds the module <paramref name="cursor"/> marks, and gives the notice of it.</summary>
    public string Build(int cursor)
    {
        var built = stores.Catalogue.Buy(stores.Today, cursor);
        stores.Track(built.Day);
        return built.Notice;
    }

    /// <summary>Buys one pack of the option <paramref name="cursor"/> marks, and gives the notice of it.</summary>
    public string Buy(SupplyCursor cursor)
    {
        var today = stores.Today;
        var bought = tender.Buy(today, cursor.Chosen(pages.Board(today)));
        stores.Track(bought.Day);
        return bought.Notice;
    }
}

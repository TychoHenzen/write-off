using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;

namespace WriteOff.Game.Bay;

/// <summary>
/// The Tender's counter in the bay: it sells the sorted stock, in the bins and in store, and buys supplies, as
/// <see cref="Tender"/> rules, and puts what changed into the station's stores and the bay's bins.
/// </summary>
public sealed class TenderDesk(StationStores stores, Tender tender, DayPages pages)
{
    /// <summary>The buyer chosen for reactor cores.</summary>
    public HazmatBuyer HazmatBuyer { get; private set; } = HazmatBuyer.LicensedHandler;

    /// <summary>Whether the Tender calls today.</summary>
    public bool Calls => tender.Calls(stores.Today.Number);

    /// <summary>What the Tender's absence today comes to, for the notice.</summary>
    public string Away() => tender.Away(stores.Today);

    /// <summary>Chooses the buyer for reactor cores.</summary>
    public void ChooseHazmatBuyer(HazmatBuyer buyer)
    {
        HazmatBuyer = buyer;
    }

    /// <summary>Sells all the sorted stock for credits, and gives the notice of it.</summary>
    public string Sell()
    {
        var today = stores.Today;
        var sale = tender.Sell(today, ReportStock.Of(stores.Bay.Drops.Reports, HazmatBuyer), pages.Board(today));
        if (sale.Day != today)
        {
            stores.Track(sale.Day);
            stores.Bay.Berth.Fitting.EmptyStock();
        }

        return sale.Notice;
    }

    /// <summary>Whether the bay currently holds a reactor core that can be sold.</summary>
    public bool HasHazmatCores =>
        stores.Bay.Drops.Reports.OfType<HazmatReport>().Any(report => report.Cores.Count > 0);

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

using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The Tender's counter in the bay: it sells the sorted stock, in the bins and in store, and buys supplies, as
/// <see cref="Tender"/> rules, and puts what changed into the station's stores and the bay's bins.
/// </summary>
public sealed class TenderDesk(StationStores stores, Tender tender, DayPages pages)
{
    /// <summary>The key of each pack the Tender sells, and the supply it holds.</summary>
    public static readonly (StringName Action, SupplyKind Kind)[] Packs =
    [
        (UiActions.BuyFood, SupplyKind.Food),
        (UiActions.BuyWater, SupplyKind.Water),
        (UiActions.BuyOxygen, SupplyKind.Oxygen),
        (UiActions.BuyFuel, SupplyKind.Fuel),
    ];

    /// <summary>Whether the Tender calls today.</summary>
    public bool Calls => tender.Calls(stores.Today.Number);

    /// <summary>What the Tender's absence today comes to, for the notice.</summary>
    public string Away() => tender.Away(stores.Today);

    /// <summary>Sells all the sorted stock for credits, and gives the notice of it.</summary>
    public string Sell()
    {
        var today = stores.Today;
        var sale = tender.Sell(today, ReportStock.Of(stores.Bay.Drops.Reports), pages.Board(today.Number));
        if (sale.Day != today)
        {
            stores.Track(sale.Day);
            stores.Bay.Berth.Fitting.EmptyStock();
        }

        return sale.Notice;
    }

    /// <summary>Buys one pack of <paramref name="kind"/> with credits, and gives the notice of it.</summary>
    public string Buy(SupplyKind kind)
    {
        var today = stores.Today;
        var bought = tender.Buy(today, kind, pages.Board(today.Number));
        stores.Track(bought.Day);
        return bought.Notice;
    }
}

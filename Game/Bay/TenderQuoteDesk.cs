using WriteOff.Core.Sorting;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>Keeps the visible Tender quote until the player accepts that exact settlement.</summary>
internal sealed class TenderQuoteDesk(StationStores stores, PageScreen screen, DayPages pages)
{
    private TenderQuote? _visible;

    public void Show(HazmatBuyer buyer, string notice = "") => Show(Current(buyer), notice);

    public TenderQuote? Confirm(HazmatBuyer buyer)
    {
        var current = Current(buyer);
        if (_visible is not null && _visible.Matches(current))
        {
            return current;
        }

        Show(current, "Stock or prices changed. Check the updated quote, then sell again.");
        return null;
    }

    public void Clear() => _visible = null;

    private TenderQuote Current(HazmatBuyer buyer) =>
        pages.Quote(stores.Today, ReportStock.Of(stores.Bay.Drops.Reports), buyer);

    private void Show(TenderQuote quote, string notice)
    {
        _visible = quote;
        screen.Open(pages.Tender(quote.Today, quote.InBay, quote.Buyer) with { Notice = notice });
    }
}

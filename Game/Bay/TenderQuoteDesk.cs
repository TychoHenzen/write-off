using WriteOff.Core.Sorting;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>Keeps the visible Tender quote until the player accepts that exact settlement.</summary>
internal sealed class TenderQuoteDesk(StationStores stores, PageScreen screen, DayPages pages)
{
    private TenderQuote? _visible;

    public PageText Render(HazmatBuyer buyer, string notice = "") => Render(Current(buyer), notice);

    public TenderQuote? Confirm(HazmatBuyer buyer)
    {
        var current = Current(buyer);
        if (_visible is not null && _visible.Matches(current))
        {
            return current;
        }

        screen.Open(Render(current, "Stock or prices changed. Check the updated quote, then sell again."));
        return null;
    }

    public void Clear() => _visible = null;

    private TenderQuote Current(HazmatBuyer buyer) =>
        pages.Quote(stores.Today, ReportStock.Of(stores.Bay.Drops.Reports), buyer);

    private PageText Render(TenderQuote quote, string notice)
    {
        _visible = quote;
        return pages.Tender(quote.Today, quote.InBay, quote.Buyer) with { Notice = notice };
    }
}

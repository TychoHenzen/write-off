using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderStaleProof(BreakingBay bay)
{
    public TenderSaleProof.ExpectedSale ReadLateStock(TenderSaleProof.ExpectedSale sale)
    {
        var live = ReportStock.Of(bay.Drops.Reports).ToArray();
        var extra = live.Sum(sale.Board.Worth) - sale.LiveStock.Sum(sale.Board.Worth);
        SmokeChecks.ExpectAbove((float)extra, 0, "market value added by the late sorted plate");
        return sale with
        {
            ExpectedPayout = sale.ExpectedPayout + extra,
            MarketRemainder = sale.MarketRemainder + extra,
            LiveStock = live,
        };
    }

    public void ExpectRefreshed(TenderSaleProof.ExpectedSale sale, PageScreen page)
    {
        var today = bay.Stores.Today;
        SmokeChecks.ExpectEqual(today.Credits, sale.Credits, "stale click does not pay credits");
        SmokeChecks.ExpectEqual(today.Stock.Lots.SequenceEqual(sale.Today.Stock.Lots), true,
            "stale click keeps station stock");
        SmokeChecks.ExpectEqual(today.FilledOffers.SequenceEqual(sale.Today.FilledOffers), true,
            "stale click does not fill contract offers");
        SmokeChecks.ExpectEqual(today.Sales.SequenceEqual(sale.Today.Sales), true, "stale click records no sale");
        SmokeChecks.ExpectEqual(ReportStock.Of(bay.Drops.Reports).SequenceEqual(sale.LiveStock), true,
            "stale click does not remove live sorted stock");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("updated quote"), true, "the stale quote notice");
        TenderSaleProof.ExpectVisibleQuote(page, sale.Offer, sale.MarketRemainder);
        Godot.GD.Print($"TENDER STALE: credits unchanged {today.Credits}; offers, live and stored stock unchanged");
    }
}

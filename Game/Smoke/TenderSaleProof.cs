using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderSaleProof(BreakingBay bay, RigidBody3D benchPlate)
{
    public async Task<ExpectedSale> Prepare(SceneTree tree, PageScreen page)
    {
        var today = bay.Stores.Today;
        var alloy = new StockLot("light_alloy", Grade.A, 250);
        bay.Stores.Track(today with { Stock = today.Stock.Plus([alloy]) });
        var trade = DataFiles.Load<TradeTunables>("trade.json");
        var offer = new ContractBook(trade).Open(bay.Stores.Today).Single(candidate => candidate.Day == 3);
        var board = new PriceRelay(trade).Board(today.Number, today.Sales);
        var sorted = bay.Stores.Today.Stock.Plus(ReportStock.Of(bay.Drops.Reports));
        var marketRemainder = board.Worth(alloy with { Kilograms = 50 });
        var otherMarket = sorted.Lots.Where(lot => lot.Channel != alloy.Channel).Sum(board.Worth);
        var payout = offer.Pays + marketRemainder + otherMarket;
        SmokeChecks.ExpectAbove((float)sorted.Lots.Sum(lot => lot.Kilograms), 0, "the stock offered to the Tender");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        ExpectVisibleQuote(page, offer, marketRemainder + otherMarket);
        return new ExpectedSale
        {
            Today = bay.Stores.Today,
            Alloy = alloy,
            Offer = offer,
            Board = board,
            Credits = bay.Stores.Today.Credits,
            ExpectedPayout = payout,
            MarketRemainder = marketRemainder + otherMarket,
            LiveStock = ReportStock.Of(bay.Drops.Reports).ToArray(),
        };
    }

    public ExpectedSale ReadLateStock(ExpectedSale sale)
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

    public void ExpectRefreshed(ExpectedSale sale, PageScreen page)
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
        ExpectVisibleQuote(page, sale.Offer, sale.MarketRemainder);
    }

    public void ExpectResult(ExpectedSale sale, double payout, PageScreen page)
    {
        SmokeChecks.ExpectEqual(System.Math.Abs(payout - sale.ExpectedPayout) < 0.0001, true,
            $"the exact independently calculated credits gained: {payout}, expected {sale.ExpectedPayout}");
        SmokeChecks.ExpectEqual(bay.Stores.Today.FilledOffers.Contains(sale.Offer.Day), true,
            "whether the 200 kg light alloy offer was filled");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Sales.Where(record => record.Day == sale.Today.Number &&
            record.Channel == sale.Alloy.Channel).Sum(record => record.Kilograms), 50.0,
            "the light alloy kilograms sold to the market after the contract");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Paid ", System.StringComparison.Ordinal) &&
            page.Notice.Text.Contains(" cr in all", System.StringComparison.Ordinal), true,
            $"the sale notice and exact payout {page.Notice.Text}");
        ExpectStockRemoved(page);
    }

    private static void ExpectVisibleQuote(PageScreen page, ContractOffer offer, double marketRemainder)
    {
        var settlement = page.Cards.GetChildren().OfType<PanelContainer>()
            .Select(panel => (VBoxContainer)panel.GetChild(0))
            .Single(content => content.GetChild<Label>(0).Text == "Settlement").GetChild<Label>(1).Text;
        SmokeChecks.ExpectEqual(settlement.Contains($"Contract payout: {offer.Pays:#,0} cr",
                System.StringComparison.Ordinal) &&
            settlement.Contains($"market remainder: {marketRemainder:#,0} cr", System.StringComparison.Ordinal),
            true, $"the visible contract and market quote: {settlement}");
    }

    private void ExpectStockRemoved(PageScreen page)
    {
        SmokeChecks.ExpectEqual(bay.Drops.Caught().Count(), 1, "the pieces left in the bay after the sale");
        SmokeChecks.ExpectEqual(bay.Drops.Caught().Contains(benchPlate), true, "whether the bench kept its plate");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Stock.IsEmpty, true, "whether any stock is held after the sale");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms), 0.0,
            "the kilograms removed from station stock");
        SmokeChecks.ExpectEqual(ReportStock.Of(bay.Drops.Reports).Count, 0,
            "the sorted stock removed from the bay's bins");
        var sell = page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == "Sell stock");
        SmokeChecks.ExpectEqual(sell.Disabled, true, "whether selling is disabled when the stock is empty");
    }

    internal readonly record struct ExpectedSale
    {
        public required StationDay Today { get; init; }
        public required StockLot Alloy { get; init; }
        public required ContractOffer Offer { get; init; }
        public required PriceBoard Board { get; init; }
        public required double Credits { get; init; }
        public required double ExpectedPayout { get; init; }
        public required double MarketRemainder { get; init; }
        public required StockLot[] LiveStock { get; init; }
    }
}

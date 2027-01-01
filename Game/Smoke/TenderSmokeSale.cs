using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderSmokeSale(BreakingBay bay, RigidBody3D benchPlate)
{
    private BreakingBay Bay { get; } = bay;
    private RigidBody3D BenchPlate { get; } = benchPlate;
    private const int SettleFrames = 30;

    public async Task SellStock(SceneTree tree, PageScreen page)
    {
        var today = Bay.Stores.Today;
        var alloy = new StockLot("light_alloy", Grade.A, 250);
        Bay.Stores.Track(today with { Stock = today.Stock.Plus([alloy]) });
        var offer = new ContractBook(DataFiles.Load<TradeTunables>("trade.json")).Open(Bay.Stores.Today)
            .Single(candidate => candidate.Day == 3);
        var board = new PriceRelay(DataFiles.Load<TradeTunables>("trade.json"))
            .Board(Bay.Stores.Today.Number, Bay.Stores.Today.Sales);
        var credits = Bay.Stores.Today.Credits;
        var kilograms = Bay.Stores.Today.Stock.Plus(ReportStock.Of(Bay.Drops.Reports))
            .Lots.Sum(lot => lot.Kilograms);
        var marketRemainder = board.Worth(alloy with { Kilograms = 50 });
        var otherMarket = Bay.Stores.Today.Stock.Plus(ReportStock.Of(Bay.Drops.Reports)).Lots
            .Where(lot => lot.Channel != alloy.Channel).Sum(board.Worth);
        var expectedPayout = offer.Pays + marketRemainder + otherMarket;
        SmokeChecks.ExpectAbove((float)kilograms, 0, "the sorted stock offered to the Tender");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        var settlement = page.Cards.GetChildren().OfType<PanelContainer>()
            .Select(panel => (VBoxContainer)panel.GetChild(0))
            .Single(content => content.GetChild<Label>(0).Text == "Settlement").GetChild<Label>(1).Text;
        SmokeChecks.ExpectEqual(settlement.Contains($"Contract payout: {offer.Pays:#,0} cr", System.StringComparison.Ordinal) &&
            settlement.Contains($"market remainder: {marketRemainder + otherMarket:#,0} cr",
                System.StringComparison.Ordinal), true, $"the visible contract and market quote: {settlement}");
        var extra = new StockLot("ferrous", Grade.A, 5);
        Bay.Stores.Track(Bay.Stores.Today with { Stock = Bay.Stores.Today.Stock.Plus([extra]) });
        expectedPayout += board.Worth(extra);
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var payout = Bay.Stores.Today.Credits - credits;
        SmokeChecks.ExpectEqual(System.Math.Abs(payout - expectedPayout) < 0.0001, true,
            $"the exact independently calculated credits gained: {payout}, expected {expectedPayout}");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.FilledOffers.Contains(offer.Day), true,
            "whether the 200 kg light alloy offer was filled");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Sales.Where(sale => sale.Day == today.Number &&
            sale.Channel == alloy.Channel).Sum(sale => sale.Kilograms), 50.0,
            "the light alloy kilograms sold to the market after the contract");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Paid ", System.StringComparison.Ordinal) &&
            page.Notice.Text.Contains(" cr in all", System.StringComparison.Ordinal), true,
            $"the sale notice and exact payout {page.Notice.Text}");
        ExpectStockRemoved(page);
    }

    private void ExpectStockRemoved(PageScreen page)
    {
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Count(), 1, "the pieces left in the bay after the sale");
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(BenchPlate), true, "whether the bench kept its plate");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stock.IsEmpty, true, "whether any stock is held after the sale");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms), 0.0,
            "the kilograms removed from station stock");
        SmokeChecks.ExpectEqual(ReportStock.Of(Bay.Drops.Reports).Count, 0,
            "the sorted stock removed from the bay's bins");
        SmokeChecks.ExpectEqual(FindAction(page, "Sell stock").Disabled, true,
            "whether selling is disabled when the stock is empty");
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);
}

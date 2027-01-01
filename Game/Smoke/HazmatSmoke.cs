using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>A reactor core cut from the wreck reaches the hazmat locker and shows both buyers' offers.</summary>
public partial class HazmatSmoke : Node
{
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, "dev_reactor_core_in_locker");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);

        var report = DropSmoke.Report<HazmatReport>(Bay, "hazmat_locker");
        SmokeChecks.ExpectEqual(report.Cores.Count > 0, true, "whether a reactor core reached the hazmat locker");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "licensed handler offers a bounty of 600 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "broker offers 900 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "no questions asked");
        var lots = ReportStock.Of(Bay.Drops.Reports).Where(lot => lot.Channel == HazmatTerms.Channel).ToList();
        SmokeChecks.ExpectEqual(lots.Count > 0, true, "whether the locker has reactor cores for sale");
        SmokeChecks.ExpectEqual(lots.All(lot => lot.Offer == 600 && lot.Buyer == "the licensed handler"), true,
            "whether each core has the licensed handler's bounty");

        var trade = DataFiles.Load<TradeTunables>("trade.json");
        var saleDay = TenderDay(trade);
        ExpectConfiguredPayouts(lots, trade, saleDay);
        await ExpectBrokerSale(tree, trade);
        SmokeChecks.Pass(this);
    }

    private static void ExpectConfiguredPayouts(IReadOnlyList<StockLot> lots, TradeTunables trade, StationDay saleDay)
    {
        var tender = new Tender(trade);
        var board = new PriceRelay(trade).Board(saleDay.Number);
        foreach (var buyer in new[] { HazmatBuyer.LicensedHandler, HazmatBuyer.Broker })
        {
            var stock = trade.Hazmat.ForBuyer(new Stockroom { Lots = lots }, buyer);
            var sale = tender.Sell(saleDay, stock.Lots, board);
            var offer = buyer == HazmatBuyer.Broker ? trade.Hazmat.BrokerOffer : trade.Hazmat.HandlerBountyCredits;
            var name = buyer == HazmatBuyer.Broker ? "the broker" : "the licensed handler";
            SmokeChecks.ExpectEqual(sale.Day.Credits - saleDay.Credits, offer * lots.Count,
                $"whether each core pays {name} exactly once");
            SmokeChecks.ExpectEqual(sale.Notice.Contains($"to {name}", System.StringComparison.Ordinal), true,
                $"whether the sale pays {name}");
        }
    }

    private StationDay TenderDay(TradeTunables trade) =>
        Bay.Stores.Today with { Number = trade.TenderFirstDay, Stock = Stockroom.Empty };

    private async Task ExpectBrokerSale(SceneTree tree, TradeTunables trade)
    {
        var lots = ReportStock.Of(Bay.Drops.Reports).Where(lot => lot.Channel == HazmatTerms.Channel).ToList();
        var saleDay = TenderDay(trade);
        Bay.Stores.Track(saleDay);
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        SmokeChecks.ExpectEqual(
            page.Text.Contains("Market value before contracts 600 cr", System.StringComparison.Ordinal),
            true, $"the selected handler offer on the Tender page: {page.Text}");
        await SmokeChecks.Tap(tree, UiActions.SupplyRight);
        var brokerQuote = "Market value before contracts 900 cr (hazmat buyer: broker)";
        SmokeChecks.ExpectEqual(page.Text.Contains(brokerQuote, System.StringComparison.Ordinal), true,
            $"the selected broker offer on the Tender page: {page.Text}");
        SmokeChecks.ExpectEqual(page.Text.Contains("hazmat buyer", System.StringComparison.Ordinal), true,
            "whether the Tender page shows the buyer selection hint");
        var credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits - credits, trade.Hazmat.BrokerOffer * lots.Count,
            "whether the selected broker pays for each reactor core exactly once");
    }
}

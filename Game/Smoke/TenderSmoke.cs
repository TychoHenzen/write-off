using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>A scripted Tender call that sells stock, buys supplies and builds the recycler.</summary>
public partial class TenderSmoke : Node
{
    // Half a second for the fields to draw each piece in and the signs to read it.
    private const int SettleFrames = 30;

    private RigidBody3D _benchPlate = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        await SmokeChecks.Tap(tree, "dev_sort_stock");
        LayPlateOnBench();
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectAbove(Bay.Drops.Caught().Count(), 1, "the pieces sorted in the bay and on the bench");
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(_benchPlate), true, "whether the bench holds its plate");
        await ExpectAway(tree, page, 1);
        await StationChecks.EndDays(tree, 1);
        await ExpectAway(tree, page, 2);
        await StationChecks.EndDays(tree, 1);
        await ExpectCall(tree, page);
        await StationChecks.EndDays(tree, 1);
        await ExpectAway(tree, page, 4);
        SmokeChecks.Pass(this);
    }

    // Leaves one plate on the bench so the Tender cannot sell it.
    private void LayPlateOnBench()
    {
        var plate = new PartCutter(Bay.Ship).CutFree(part => part.Kind == PartKind.Plate);
        SmokeChecks.ExpectEqual(plate is not null, true, "whether a plate was left to cut free for the bench");
        _benchPlate = DropSmoke.Place(Bay, plate!.Id, DropSmoke.Center(Bay, "strip_bench"));
    }

    private async Task ExpectAway(SceneTree tree, PageScreen page, int day)
    {
        var credits = Bay.Stores.Today.Credits;
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day, "the day");
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
        SmokeChecks.ExpectEqual(page.IsOpen, false, $"whether the supply screen is up on day {day}");
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        SmokeChecks.ExpectEqual(page.IsOpen, false, $"whether the Tender's page is up on day {day}");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits, $"the credits after a sale on day {day}");
    }

    private async Task ExpectCall(SceneTree tree, PageScreen page)
    {
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, 3, "the day");
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        var call = page.Text;
        SmokeChecks.ExpectEqual(call.Contains("The Tender is here, day 3"), true, $"the Tender's call {call}");
        PageChecks.ExpectNoHeadline(page, "the Tender's call");

        await SellStock(tree, page);
        PageChecks.ExpectFits(page);
        var supplies = new SupplyScreenChecks(Bay, page);
        await supplies.SkipACall(tree);
        var supplyPurchases = new SupplyPurchaseChecks(Bay, page);
        await supplyPurchases.BuyBulkWater(tree);
        await supplyPurchases.BuyWithoutCredits(tree);
        await new CatalogueChecks(Bay, page).BuildTheRecycler(tree);
        await SmokeChecks.Tap(tree, UiActions.PriceBoard);
        PageChecks.ExpectFits(page);
        await SmokeChecks.Tap(tree, UiActions.PriceBoard);
    }

    private async Task SellStock(SceneTree tree, PageScreen page)
    {
        var credits = Bay.Stores.Today.Credits;
        var kilograms = Bay.Stores.Today.Stock.Plus(ReportStock.Of(Bay.Drops.Reports))
            .Lots.Sum(lot => lot.Kilograms);
        SmokeChecks.ExpectAbove((float)kilograms, 0, "the sorted stock offered to the Tender");
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var payout = Bay.Stores.Today.Credits - credits;
        SmokeChecks.ExpectAbove((float)payout, 0, "the exact credits gained from the sale");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains($"Paid {payout:#,0} cr in all"), true,
            $"the sale notice and exact payout {page.Notice.Text}");
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Count(), 1, "the pieces left in the bay after the sale");
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(_benchPlate), true, "whether the bench kept its plate");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stock.IsEmpty, true, "whether any stock is held after the sale");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms), 0.0,
            "the kilograms removed from station stock");
        SmokeChecks.ExpectEqual(ReportStock.Of(Bay.Drops.Reports).Count, 0,
            "the sorted stock removed from the bay's bins");
        SmokeChecks.ExpectEqual(page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Sell stock").Disabled, true,
            "whether selling is disabled when the stock is empty");
    }
}

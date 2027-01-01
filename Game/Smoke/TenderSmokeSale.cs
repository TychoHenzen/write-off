using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderSmokeSale(BreakingBay bay, RigidBody3D benchPlate)
{
    private BreakingBay Bay { get; } = bay;
    private RigidBody3D BenchPlate { get; } = benchPlate;
    private const int SettleFrames = 30;

    public async Task SellStock(SceneTree tree, PageScreen page)
    {
        var credits = Bay.Stores.Today.Credits;
        var kilograms = Bay.Stores.Today.Stock.Plus(ReportStock.Of(Bay.Drops.Reports))
            .Lots.Sum(lot => lot.Kilograms);
        SmokeChecks.ExpectAbove((float)kilograms, 0, "the sorted stock offered to the Tender");
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var payout = Bay.Stores.Today.Credits - credits;
        SmokeChecks.ExpectAbove((float)payout, 0, "the exact credits gained from the sale");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains($"Paid {payout:#,0} cr in all"), true,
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

using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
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
        Bay.Berth.DockSeed(1);
        await SmokeChecks.PhysicsFrames(tree, 60);
        Bay.Berth.DockSeed(1);
        await SmokeChecks.PhysicsFrames(tree, 60);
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
        await StationChecks.EndDays(tree, 2);
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        await SellCore(tree, page, "the licensed handler", 600);
        var credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits, "the credits after selling the same core again");

        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        Bay.Berth.DockSeed(1);
        await SmokeChecks.PhysicsFrames(tree, 60);
        await SmokeChecks.Tap(tree, "dev_reactor_core_in_locker");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        await SmokeChecks.Tap(tree, UiActions.SupplyRight);
        await SellCore(tree, page, "the broker", 900);
        credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits, "the credits after selling the broker core again");
        SmokeChecks.Pass(this);
    }

    private async Task SellCore(SceneTree tree, PageScreen page, string buyer, double offer)
    {
        SmokeChecks.ExpectEqual(page.Text.Contains($"from {buyer}"), true, $"the hazmat buyer {buyer}: {page.Text}");
        var credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits >= credits + offer, true, $"the payment from {buyer}");
    }
}

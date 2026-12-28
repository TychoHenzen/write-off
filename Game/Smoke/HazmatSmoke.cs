using System.Linq;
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
        await SmokeChecks.Tap(tree, "dev_reactor_core_in_locker");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await StationChecks.EndDays(tree, 2);

        var report = DropSmoke.Report<HazmatReport>(Bay, "hazmat_locker");
        SmokeChecks.ExpectEqual(report.Cores.Count > 0, true, "whether a reactor core reached the hazmat locker");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "licensed handler offers a bounty of 600 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "broker offers 900 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "no questions asked");
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        var core = ReportStock.Of(Bay.Drops.Reports).Single(lot => lot.Channel == HazmatTerms.Channel);
        SmokeChecks.ExpectEqual(page.Text.Contains("Reactor core buyer: licensed handler", System.StringComparison.Ordinal),
            true, "whether the handler is the selected core buyer");
        await SmokeChecks.Tap(tree, UiActions.SupplyRight);
        SmokeChecks.ExpectEqual(page.Text.Contains("Reactor core buyer: broker", System.StringComparison.Ordinal),
            true, "whether the broker can be selected at the Tender");
        var credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits + 900, "the broker's core payout");
        SmokeChecks.ExpectEqual(Bay.Drops.Reports.OfType<HazmatReport>().Single().Cores.Count, 0,
            "whether the sold core left the hazmat locker");
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits + 900, "whether the sold core can be sold again");
        SmokeChecks.ExpectEqual(core.Offer, 600, "the handler's bounty available for the other buyer");
        await SmokeChecks.Tap(tree, "dev_reactor_core_in_locker");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Drops.Reports.OfType<HazmatReport>().Single().Cores.Count > 0, true,
            "whether another core can be offered to the handler");
        await SmokeChecks.Tap(tree, UiActions.SupplyLeft);
        var handlerCredits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, handlerCredits + 600, "the handler's core payout");
        SmokeChecks.Pass(this);
    }
}

using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted run of a new game through 7 days. Each day flies out, scans a hauler and tows it home, breaks it in the
/// jaws and bins the pieces, sells to the Tender and buys supplies on the days it calls, and sleeps. The check ends on
/// the night screen of day 7, which shows the runway.
/// </summary>
public partial class SevenDaySmoke : Node
{
    private const int Days = 7;
    private const int TenderEvery = 3;

    // Half a second for the fields to draw each piece in and the signs to read it.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        for (var day = 1; day <= Days; day++)
        {
            SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day, "the day at dawn, with no rescue on the way");
            await DayRun.BringHome(Bay, Hangar);
            await Break(tree);
            if (day % TenderEvery == 0)
            {
                await Trade(tree);
            }

            if (day < Days)
            {
                await StationChecks.EndDays(tree, 1);
            }
        }

        await SmokeChecks.Tap(tree, UiActions.EndDay);
        PageChecks.ExpectHeadline(Bay.Hud.GetNode<PageScreen>("PageLayer/Page"));
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, Days, "the day of the last night screen");
        SmokeChecks.Pass(this);
    }

    private async Task Break(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_sort_stock");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectAbove(Bay.Drops.Caught().Count(), 0, "the pieces cut from the wreck and binned");
    }

    private async Task Trade(SceneTree tree)
    {
        var credits = Bay.Stores.Today.Credits;
        await SmokeChecks.Tap(tree, UiActions.OpenTender);
        await SmokeChecks.Tap(tree, UiActions.TenderSell);
        SmokeChecks.ExpectAbove((float)Bay.Stores.Today.Credits, (float)credits, "the credits after the sale");
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
        // Food, water and oxygen, each in its standard pack. A new need starts at its standard option.
        await SmokeChecks.Tap(tree, UiActions.BuySupply);
        await SmokeChecks.Tap(tree, UiActions.SupplyDown);
        await SmokeChecks.Tap(tree, UiActions.BuySupply);
        await SmokeChecks.Tap(tree, UiActions.SupplyDown);
        await SmokeChecks.Tap(tree, UiActions.BuySupply);
        // Back to food for the next call, round from the last need.
        await SmokeChecks.Tap(tree, UiActions.SupplyUp);
        await SmokeChecks.Tap(tree, UiActions.SupplyUp);
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
    }
}

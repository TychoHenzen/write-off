using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the shadow pass and the workshop bench. With no battery bank the bay goes from sunlit to the
/// floodlit shadow to dark and back. The player then installs the wreck's battery bank with the use key at no cost,
/// and the floodlights stay on where they went out before.
/// </summary>
public partial class ShadowPassSmoke : Node
{
    // Half a second for the fields to draw the bank in and the bench's sign to read it.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        ShadowChecks.ExpectSunlit(Bay);
        await ExpectNightLine(tree, "Power through the shadow: 3 h of 4 h");

        await IgnoreMissingBank(tree);
        await SmokeChecks.Tap(tree, "dev_shadow_starts");
        ShadowChecks.ExpectFloodlit(Bay);
        await SmokeChecks.Tap(tree, "dev_fuel_cells_run_out");
        ShadowChecks.ExpectDark(Bay);
        await SmokeChecks.Tap(tree, "dev_sun_returns");
        ShadowChecks.ExpectSunlit(Bay);

        await Install(tree);
        await ExpectNightLine(tree, "Power through the shadow: 4 h of 4 h, 1 h to spare");

        // The last hour of the pass, when the lights were out before the bank.
        await SmokeChecks.Tap(tree, "dev_fuel_cells_run_out");
        ShadowChecks.ExpectFloodlit(Bay);
        SmokeChecks.Pass(this);
    }

    private async Task IgnoreMissingBank(SceneTree tree)
    {
        Bay.Berth.DockSeed(1234);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, "dev_bank_on_bench");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var report = Bay.Drops.Reports.OfType<WorkshopReport>().Single();
        var ready = report.Ready!;
        var bank = ready.Parts[0].Id;
        Bay.Berth.NextSeed = 1;
        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        SmokeChecks.ExpectEqual(
            Bay.Ship.Bodies.Find(bank) is not RigidBody3D,
            true,
            "whether the old bank still has a loose body in the ship registry");

        var bench = Bay.GetNode<Node3D>("Workshop").GlobalPosition;
        Bay.Player.GlobalPosition = bench + new Vector3(0, 0.6f, 2.8f);
        Bay.Player.LookAt(bench + new Vector3(0, -0.2f, 0));
        await SmokeChecks.PhysicsFrames(tree, 2);
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 1);
        Bay.GetNode<Workshop>("Workshop").Use(report);
        Input.ActionRelease(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.BatteryBanks, 0, "the installed banks after using the stale report");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Visible, false, "whether using the stale report showed a notice");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Text, string.Empty, "the notice after using the stale report");
        await SmokeChecks.PhysicsFrames(tree, 536);
    }

    private async Task Install(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_bank_on_bench");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var bank = Bay.Drops.Reports.OfType<WorkshopReport>().Single().Ready!.Parts[0].Id;
        var credits = Bay.Stores.Today.Credits;
        var bench = Bay.GetNode<Node3D>("Workshop").GlobalPosition;
        Bay.Player.GlobalPosition = bench + new Vector3(0, 0.6f, 2.8f);
        Bay.Player.LookAt(bench + new Vector3(0, -0.2f, 0));
        await SmokeChecks.PhysicsFrames(tree, 2);

        await SmokeChecks.Hold(tree, ToolControls.UseTool, 2);
        await SmokeChecks.PhysicsFrames(tree, 2);

        SmokeChecks.ExpectEqual(Bay.Stores.Today.BatteryBanks, 1, "the installed battery banks");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, credits, "the credits after installing");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Find(bank) is null, true, "whether the bank left the bay");
        var shown = Bay.GetNode<Node3D>("Workshop/Installed/Bank1").Visible;
        SmokeChecks.ExpectEqual(shown, true, "whether the bench shows the installed bank");
        SmokeChecks.ExpectEqual(ReportStock.Of(Bay.Drops.Reports).Count, 0, "the lots up for sale");
    }

    private async Task ExpectNightLine(SceneTree tree, string line)
    {
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        var night = Bay.Hud.GetNode<PageScreen>("PageLayer/Page").Text;
        SmokeChecks.ExpectEqual(night.Contains(line), true, $"whether the night screen {night} reads {line}");
        await SmokeChecks.Tap(tree, UiActions.PriceBoard);
        await SmokeChecks.Tap(tree, UiActions.EndDay);
    }
}

using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

internal static class WorkshopSmokeChecks
{
    public static async Task UseStaleReport(SceneTree tree, BreakingBay bay, WorkshopReport report)
    {
        var bank = report.Ready!.Parts[0].Id;
        SmokeChecks.ExpectEqual(
            bay.Ship.Bodies.Find(bank) is not RigidBody3D,
            true,
            "whether the old bank still has a loose body in the ship registry");
        var bench = bay.GetNode<Node3D>("Workshop").GlobalPosition;
        bay.Player.GlobalPosition = bench + new Vector3(0, 0.6f, 2.8f);
        bay.Player.LookAt(bench + new Vector3(0, -0.2f, 0));
        await SmokeChecks.PhysicsFrames(tree, 2);
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 1);
        bay.GetNode<Workshop>("Workshop").Use(report);
        Input.ActionRelease(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(bay.Stores.Today.BatteryBanks, 0, "the installed banks after using the stale report");
        SmokeChecks.ExpectEqual(bay.Hud.Rescue.Visible, false, "whether using the stale report showed a notice");
        SmokeChecks.ExpectEqual(bay.Hud.Rescue.Text, string.Empty, "the notice after using the stale report");
        await SmokeChecks.PhysicsFrames(tree, 536);
    }
}

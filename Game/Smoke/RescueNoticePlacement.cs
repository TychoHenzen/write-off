using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="RescueNoticeSmoke"/>: where the rescue notice is drawn. A player who launches right after a
/// rescue sees it together with the shuttle's notice line, and with every other readout of the bay and the cockpit,
/// so its whole box has to stay clear of each of their boxes.
/// </summary>
public static class RescueNoticePlacement
{
    private const string LaunchLine = "Launched. Fly up out of the bay to the ring ahead";

    public static async Task Expect(SceneTree tree, BreakingBay bay, ShuttleHud cockpit)
    {
        SmokeGui.SizeWindow(tree);
        cockpit.Say(LaunchLine);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var rescue = bay.Hud.Rescue.GetGlobalRect();
        foreach (var (name, other) in Readouts(bay.Hud, cockpit))
        {
            SmokeChecks.ExpectEqual(
                rescue.Intersects(other),
                false,
                $"whether the rescue notice {rescue} covers {name} {other}");
        }
    }

    private static IEnumerable<(string, Rect2)> Readouts(HudLayer hud, ShuttleHud cockpit) =>
    [
        ("the speed", hud.Speed.GetGlobalRect()),
        ("the tool panel", hud.Tool.GetGlobalRect()),
        ("the work gauge", hud.Readouts.Work.GetGlobalRect()),
        ("the suit alert", hud.Readouts.Alert.GetGlobalRect()),
        ("the suit readout", hud.Readouts.Vitals.GetGlobalRect()),
        ("the supplies", hud.Supplies.GetGlobalRect()),
        ("the ship's name", hud.Nameplate.GetGlobalRect()),
        ("the inspection", hud.Inspection.GetGlobalRect()),
        ("the shuttle's status", cockpit.Status.GetGlobalRect()),
        ("the shuttle's line", cockpit.Notice.GetGlobalRect()),
        ("the scan panels", cockpit.GetNode<Control>("Scans").GetGlobalRect()),
        ("the tow panel", cockpit.GetNode<Control>("Tow").GetGlobalRect()),
    ];
}

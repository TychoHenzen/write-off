using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Checks visibility and actual station panel bounds at two window sizes.</summary>
internal static class StationStatusPlacement
{
    internal static async System.Threading.Tasks.Task Check(BreakingBay bay, SceneTree tree)
    {
        SmokeGui.SizeWindow(tree, new Vector2I(1280, 720));
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, UiActions.ToggleStationStatus);
        SmokeChecks.ExpectEqual(bay.Hud.Supplies.Visible, true, "station details visible on demand");
        ExpectClear(bay);
        SmokeGui.SizeWindow(tree, new Vector2I(1920, 1080));
        await SmokeChecks.PhysicsFrames(tree, 2);
        ExpectClear(bay);
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
    }

    // The panel overlaps none of the HUD's other text, and the help, two lines longer, still clears the speed.
    private static void ExpectClear(BreakingBay bay)
    {
        var hud = bay.Hud;
        var panel = hud.Supplies.GetGlobalRect();
        foreach (var other in new Control[]
        {
            hud.Nameplate, hud.Inspection, hud.Tool, hud.Readouts.Work, hud.Readouts.Alert,
            hud.Readouts.Vitals, hud.Speed,
        })
        {
            var overlaps = panel.Intersects(other.GetGlobalRect());
            SmokeChecks.ExpectEqual(overlaps, false, $"whether the supplies panel covers {other.Name}");
        }

        var inspection = hud.Inspection.GetGlobalRect();
        SmokeChecks.ExpectEqual(hud.Inspection.Visible, true, "the generated inspection is shown on demand");
        SmokeChecks.ExpectEqual(inspection.Intersects(hud.Readouts.ToolSlot.GetGlobalRect()), false,
            "whether the inspection panel covers the tool slots");
        var screen = bay.GetViewport().GetVisibleRect();
        SmokeChecks.ExpectEqual(screen.Encloses(inspection), true, "whether the inspection panel is on screen");
        SmokeChecks.ExpectEqual(screen.Encloses(panel), true, "whether the supplies panel is on screen");
    }

}

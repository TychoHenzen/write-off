using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the player cuts one of the two bolts of the full fuel tank with the lance. Flames show at the cut,
/// in the player's view, burn for a few seconds and go out.
/// </summary>
public partial class LiveTankFireSmoke : Node
{
    // 1.5 s with the lance on a bolt, at 60 physics frames a second, with a few frames to spare.
    private const int LanceBoltFrames = 95;

    // ASSUMPTION: "a few seconds" is at least 2 s and at most 6 s, as #146 gives no number.
    private const int StillBurningFrames = 120;
    private const int BurntOutFrames = 240;

    // ASSUMPTION: flames that burst from the cut start within 1 m of it.
    private const float AtTheCut = 1;

    // In the ship's frame: an eye beside the fuel tank, and the nearer of the tank's two bolts to deck 2.
    private static readonly Vector3 Eye = new(-0.5f, -1.8f, -1);
    private static readonly Vector3 TankBolt = new(1.7f, -2.9f, -1);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        await BaySmoke.LookFrom(Bay, Eye, TankBolt);
        BaySmoke.ExpectTarget(Bay, TankBolt);
        var before = ShownAtTheCut().ToHashSet();

        await SmokeChecks.Hold(tree, ToolControls.UseTool, LanceBoltFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, TankBolt), null, "the tank's bolt after the lance");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 90.0, "the player's health after the fire");
        ExpectFlames(before, "right after the cut");

        await SmokeChecks.PhysicsFrames(tree, StillBurningFrames);
        ExpectFlames(before, "2 s after the cut");

        await SmokeChecks.PhysicsFrames(tree, BurntOutFrames);
        SmokeChecks.ExpectEqual(ShownAtTheCut().Except(before).Count(), 0, "the flames at the cut 6 s after it");
        SmokeChecks.Pass(this);
    }

    // The cut adds nothing else to the scene: one bolt still holds the tank, so no piece splits off.
    private void ExpectFlames(HashSet<VisualInstance3D> before, string when)
    {
        var flames = ShownAtTheCut().Except(before).ToList();
        SmokeChecks.ExpectAbove(flames.Count, 0, $"the number of flames at the cut {when}");
        var camera = GetViewport().GetCamera3D();
        var seen = flames.Any(flame => camera.IsPositionInFrustum(flame.GlobalPosition));
        SmokeChecks.ExpectEqual(seen, true, $"whether the flames are in the player's view {when}");
    }

    // Everything drawn at the cut, whatever kind of node draws it.
    private IEnumerable<VisualInstance3D> ShownAtTheCut()
    {
        var cut = Bay.Ship.ToGlobal(TankBolt);
        return Bay.FindChildren("*", nameof(VisualInstance3D), true, false)
            .Cast<VisualInstance3D>()
            .Where(shown => shown.IsVisibleInTree() && shown.GlobalPosition.DistanceTo(cut) < AtTheCut);
    }
}

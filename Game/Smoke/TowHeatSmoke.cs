using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of what the tractor beam's controls and heat gauge do around the wreck. On foot in the bay, the
/// left mouse button belongs to the suit's tools, so the beam's controls say nothing. In the ring, the gauge climbs
/// while the beam holds a wreck, and it falls again once the beam lets go.
/// </summary>
public partial class TowHeatSmoke : Node
{
    private const int HeatFrames = 120;
    private const int CoolFrames = 60;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    [Export]
    public TowReadout Readout { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await TapEveryControl(tree);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, string.Empty, "the notice after the beam's controls on foot");
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await Hangar.Ring.BuildAsync();
        var wreck = Hangar.Ring.Bodies[0];
        await SetDownBy(tree, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        await SmokeChecks.PhysicsFrames(tree, HeatFrames);
        var warm = (float)Readout.Heat.Value;
        SmokeChecks.ExpectAbove(warm, 0.05f, "the heat gauge after towing a while");
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        await SmokeChecks.PhysicsFrames(tree, CoolFrames);
        await SetDownBy(tree, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectBelow((float)Readout.Heat.Value, warm - 0.05f, "the heat gauge once the beam cooled");
        SmokeChecks.Pass(this);
    }

    private static async Task TapEveryControl(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.TowPulse);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
    }

    private async Task SetDownBy(SceneTree tree, WreckBody wreck)
    {
        Hangar.Craft.Place(wreck.Middle + new Vector3(0, 20, 170), wreck.Middle, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 1);
    }
}

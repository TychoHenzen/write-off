using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the tractor beam: the shuttle in the ring, 170 m off a tumbling wreck, locks the beam on it, and
/// pulsed shots stop its spin. The heat gauge climbs while the beam holds the wreck. The same flight burns more fuel
/// with the wreck in tow than without. Releasing the wreck clears the readout and the beam.
/// </summary>
public partial class TowSmoke : Node
{
    private const string RegistryPreparing = "Ring registry is still being prepared. Try again shortly.";
    // At 0.4 rad/s a shot, the ring file's wreck needs three shots, so five are more than enough.
    private const int MostShots = 5;
    private const int HeatFrames = 120;
    private const int FlightFrames = 150;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    [Export]
    public TowReadout Readout { get; set; } = null!;

    [Export]
    public TowLine Line { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.LongRangeScan);
        ExpectRegistryPreparing("the scan notice while the registry is being prepared");
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        ExpectRegistryPreparing("the tow notice while the registry is being prepared");
        await Hangar.Ring.BuildAsync();
        var wreck = Hangar.Ring.Bodies[0];
        SetDownBy(wreck);
        await SmokeChecks.Tap(tree, UiActions.TowPulse);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "Lock the beam on a wreck before you fire", "the notice");
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectEqual(Readout.Visible && Line.Visible, true, "whether the beam and its readout show");
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the mass in tow");
        await StopSpin(tree, wreck);
        await Warm(tree);
        await Fly(tree, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(Readout.Visible || Line.Visible, false, "whether the beam shows once released");
        SmokeChecks.ExpectEqual(Hangar.Craft.TowedMass, 0.0, "the mass in tow once released");
        SmokeChecks.Pass(this);
    }

    private void ExpectRegistryPreparing(string context) =>
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, RegistryPreparing, context);

    private static async Task StopSpin(SceneTree tree, WreckBody wreck)
    {
        var spin = wreck.AngularVelocity.Length();
        SmokeChecks.ExpectAbove(spin, 0, "the spin of the wreck in tow");
        for (var shot = 0; shot < MostShots && spin > 0; shot++)
        {
            await SmokeChecks.Tap(tree, UiActions.TowPulse);
            SmokeChecks.ExpectBelow(wreck.AngularVelocity.Length(), spin, "the spin after a pulsed shot");
            spin = wreck.AngularVelocity.Length();
        }

        SmokeChecks.ExpectEqual(spin, 0f, "the spin once the shots are fired");
    }

    private async Task Warm(SceneTree tree)
    {
        var before = (float)Readout.Heat.Value;
        await SmokeChecks.PhysicsFrames(tree, HeatFrames);
        SmokeChecks.ExpectAbove((float)Readout.Heat.Value, before + 0.05f, "the heat gauge after towing a while");
    }

    // The same flight twice, once with the wreck in tow and once without.
    private async Task Fly(SceneTree tree, WreckBody wreck)
    {
        var towed = await Burn(tree, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        var empty = await Burn(tree, wreck);
        SmokeChecks.ExpectAbove((float)towed, (float)empty * 2, "the fuel burned in tow, against the empty flight's");
    }

    private async Task<double> Burn(SceneTree tree, WreckBody wreck)
    {
        SetDownBy(wreck);
        await SmokeChecks.Hold(tree, "thrust_back", FlightFrames);
        return Hangar.Craft.FuelUsed;
    }

    private void SetDownBy(WreckBody wreck) =>
        Hangar.Craft.Place(wreck.Middle + new Vector3(0, 20, 170), wreck.Middle, ShuttleState.Flying);
}

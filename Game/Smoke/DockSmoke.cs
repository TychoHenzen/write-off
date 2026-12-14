using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of docking: the shuttle locks its beam on the ring's wreck, seed 2's hauler, at rest in the capture
/// zone in front of the bay. While the jaws hold the bay's first hauler they refuse the release. Once the player lets
/// the jaws go and the berth is empty, the release docks: the jaws' beams reach out, lock onto the very body that was
/// towed and draw it into the berth, where the hauler of its seed takes its place in the same pose. Then the player
/// flies home, leaves the shuttle and cuts the hull the jaws hold.
/// </summary>
public partial class DockSmoke : Node
{
    private const int SettleFrames = 10;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var wreck = Hangar.Ring.Bodies[0];
        SetDownInTheCaptureZone(wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the mass in tow");
        await ExpectRefused(tree);
        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        DockChecks.ExpectEmptyJaws(Bay);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "The jaws hold the wreck", "the notice once released");
        SmokeChecks.ExpectEqual(Hangar.Ring.Bodies.Count, 0, "the wrecks left in the ring once released");
        DockChecks.ExpectSeed2InTheJaws(Bay, await DockChecks.DrawnIn(tree, Bay, wreck));
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Parked, "where the shuttle is once the player leaves it");
        await DockChecks.ExpectCutHeld(tree, Bay);
        SmokeChecks.Pass(this);
    }

    // The wreck's middle sits still in the middle of the capture zone, and the shuttle sits above it at the distance
    // the beam holds a wreck, looking down at it.
    private void SetDownInTheCaptureZone(WreckBody wreck)
    {
        var towing = DataFiles.Load<TowTunables>("towing.json");
        var zone = Bay.ToGlobal(DataFiles.Load<BayLayout>("bay.json").CaptureZone.Center.ToGodot());
        var moved = wreck.GlobalTransform with { Origin = wreck.GlobalPosition + (zone - wreck.Middle) };
        Teleport.Body(wreck, moved);
        wreck.LinearVelocity = Vector3.Zero;
        wreck.AngularVelocity = Vector3.Zero;
        Hangar.Craft.Place(zone + (Vector3.Up * towing.HoldDistance), zone, ShuttleState.Flying);
    }

    // Design decision 6: the bay holds its first hauler, so the jaws refuse a second wreck and the pilot keeps it.
    private async Task ExpectRefused(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "The jaws are full", "the notice of a release the jaws refuse");
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the mass still in tow after the refusal");
        SmokeChecks.ExpectEqual(Hangar.Ring.Bodies.Count, 1, "the wrecks still in the ring after the refusal");
    }
}

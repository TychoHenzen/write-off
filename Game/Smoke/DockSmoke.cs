using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of docking: the shuttle locks its beam on the ring's wreck, seed 2's hauler, at rest in the capture
/// zone in front of the bay, and releases it there. The jaws then hold that hauler in the bay, the ring's wreck is
/// gone, and the player flies home and leaves the shuttle to cut it.
/// </summary>
public partial class DockSmoke : Node
{
    private const int SettleFrames = 10;
    private const string Seed2Title = "Seed 2: Meridian Kinetic, middle, 55 m";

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
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "The jaws hold the wreck", "the notice once released");
        ExpectSeed2InTheJaws();
        var adrift = IsInstanceValid(wreck) && wreck.IsInsideTree();
        SmokeChecks.ExpectEqual(adrift, false, "whether the wreck is still adrift in the ring");
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Parked, "where the shuttle is once the player leaves it");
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

    private void ExpectSeed2InTheJaws()
    {
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, Seed2Title, "the HUD's title");
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var built = GeneratedShipAssembly.Define(ShipGenerator.Generate(2, tunables), tunables);
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Parts.Count, built.Parts.Count, "the parts of the ship in the jaws");
    }
}

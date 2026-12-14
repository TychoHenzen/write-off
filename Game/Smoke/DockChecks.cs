using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

/// <summary>What the dock check asks of the bay and its jaws, before a wreck docks and after.</summary>
public static class DockChecks
{
    private const string Seed2Title = "Seed 2: Meridian Kinetic, middle, 55 m";

    /// <summary>How many of the jaws' emitters have their beam on.</summary>
    public static int BeamsOn(BreakingBay bay) =>
        bay.Beams.Emitters.Count(emitter => emitter.GetNode<Node3D>("Beam").Visible);

    public static void ExpectEmptyJaws(BreakingBay bay)
    {
        SmokeChecks.ExpectEqual(bay.Berth.Holding, false, "whether the jaws hold a ship once let go");
        SmokeChecks.ExpectEqual(bay.Hud.Nameplate.Text, "The jaws are empty", "the HUD's title of an empty berth");
        SmokeChecks.ExpectEqual(bay.Beams.Emitters.Count > 0, true, "whether the emitters still stand");
        SmokeChecks.ExpectEqual(BeamsOn(bay), 0, "the beams on while the jaws hold nothing");
    }

    /// <summary>
    /// Follows the wreck's body from its release until it leaves the scene, which the berth does the moment its hauler
    /// takes the body's place, and gives the pose the body had in its last frame.
    /// </summary>
    public static async Task<Transform3D> DrawnIn(SceneTree tree, BreakingBay bay, WreckBody wreck)
    {
        var last = wreck.GlobalTransform;
        var reached = 0;
        while (GodotObject.IsInstanceValid(wreck) && wreck.IsInsideTree())
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
            reached = Mathf.Max(reached, BeamsOn(bay));
            last = GodotObject.IsInstanceValid(wreck) && wreck.IsInsideTree() ? wreck.GlobalTransform : last;
        }

        SmokeChecks.ExpectEqual(reached, bay.Beams.Emitters.Count, "the beams that reached out to the wreck");
        return last;
    }

    /// <summary>
    /// The hauler of seed 2 holds the berth in the pose the towed body had when it arrived, held by every beam.
    /// </summary>
    public static void ExpectSeed2InTheJaws(BreakingBay bay, Transform3D handover)
    {
        SmokeChecks.ExpectEqual(bay.Hud.Nameplate.Text, Seed2Title, "the HUD's title");
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var built = GeneratedShipAssembly.Define(ShipGenerator.Generate(2, tunables), tunables);
        SmokeChecks.ExpectEqual(bay.Ship.Graph.Parts.Count, built.Parts.Count, "the parts of the ship in the jaws");
        var apart = handover.Origin.DistanceTo(bay.Ship.GlobalPosition);
        SmokeChecks.ExpectBelow(apart, 0.01f, "how far the towed body stood from the docked hauler");
        var docked = bay.Ship.GlobalTransform.Basis.GetRotationQuaternion();
        var turn = handover.Basis.GetRotationQuaternion().AngleTo(docked);
        SmokeChecks.ExpectBelow(turn, 0.001f, "how far the towed body was turned from the docked hauler");
        SmokeChecks.ExpectEqual(BeamsOn(bay), bay.Beams.Emitters.Count, "the beams holding the docked hauler");
    }
}

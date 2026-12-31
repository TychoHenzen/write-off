using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of a collision in tow: the beam holds a wreck that drifts toward a rock in the ring. The wreck
/// hits it, some of its parts are crushed, and the tow readout shows the lower value.
/// </summary>
public partial class TowCrushSmoke : Node
{
    // The wreck drifts at 8 m/s, so the rock 40 m off is hit in about two seconds.
    private const int MostFrames = 400;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public TowReadout Readout { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await Hangar.Ring.BuildAsync();
        var wreck = Hangar.Ring.Bodies[0];
        var middle = wreck.Middle;
        wreck.AngularVelocity = Vector3.Zero;
        wreck.LinearVelocity = new Vector3(0, 0, 8);
        Hangar.Craft.Place(middle + new Vector3(0, 0, 190), middle, ShuttleState.Flying);
        AddRock(middle + new Vector3(0, 0, 40));
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        var before = wreck.Damage.Value;
        SmokeChecks.ExpectEqual(wreck.Damage.Crushed, 0, "the parts crushed before the hit");
        await Drift(tree, wreck);
        SmokeChecks.ExpectAbove(wreck.Damage.Crushed, 0, "the parts crushed by the hit");
        SmokeChecks.ExpectBelow((float)wreck.Damage.Value, (float)before, "the wreck's value after the hit");
        SmokeChecks.ExpectEqual(Readout.Wreck.Text.Contains("Crushed 0 of"), false, "whether it shows a crush");
        SmokeChecks.Pass(this);
    }

    private static async Task Drift(SceneTree tree, WreckBody wreck)
    {
        for (var frame = 0; frame < MostFrames && wreck.Damage.Crushed == 0; frame++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
    }

    // The ring's grains sit on their own physics layer, which only a wreck in tow bumps into.
    private void AddRock(Vector3 at)
    {
        var rock = new StaticBody3D { CollisionLayer = PhysicsLayers.Grain, CollisionMask = 0 };
        rock.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = 6 } });
        Hangar.Ring.AddChild(rock);
        rock.GlobalPosition = at;
    }
}

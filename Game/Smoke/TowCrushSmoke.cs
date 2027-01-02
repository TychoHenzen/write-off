using System.Linq;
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
    // The wreck drifts at 8 m/s; leave a real gap beyond its current collision hull.
    private const int MostFrames = 400;
    private const float RockRadius = 6;
    private const float ApproachGap = 12;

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
        SmokeChecks.ExpectEqual(wreck.Damage.Crushed, 0, "the ring contains the undamaged target before setup");
        var middle = wreck.Middle;
        wreck.AngularVelocity = Vector3.Zero;
        wreck.LinearVelocity = new Vector3(0, 0, 8);
        Hangar.Craft.Place(middle + new Vector3(0, 0, 190), middle, ShuttleState.Flying);
        var rock = RockAhead(wreck);
        var contactedRock = false;
        wreck.BodyEntered += body => contactedRock |= body == rock;
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the target is actually in tow");
        var before = wreck.Damage.Value;
        SmokeChecks.ExpectEqual(wreck.Damage.Crushed, 0, "the parts crushed before the hit");
        var frames = await Drift(tree, wreck);
        SmokeChecks.ExpectAbove(frames, 2, "the drift frames before the real impact");
        SmokeChecks.ExpectEqual(contactedRock, true, "the real collision was with the placed rock");
        SmokeChecks.ExpectAbove(wreck.Damage.Crushed, 0, "the parts crushed by the hit");
        SmokeChecks.ExpectBelow((float)wreck.Damage.Value, (float)before, "the wreck's value after the hit");
        SmokeChecks.ExpectEqual(Readout.Wreck.Text.Contains("Crushed 0 of"), false, "whether it shows a crush");
        GD.Print($"TOW CRUSH: drift {frames} frames, crushed {wreck.Damage.Crushed}, " +
            $"value {before}->{wreck.Damage.Value}");
        SmokeChecks.Pass(this);
    }

    // The completed ring's actual spin determines its orientation, not a fixed assembly-time transform.
    private static Vector3 FrontOf(WreckBody wreck) =>
        wreck.GetChildren().OfType<CollisionShape3D>()
            .SelectMany(shape => ((ConvexPolygonShape3D)shape.Shape).Points.Select(shape.ToGlobal))
            .MaxBy(point => point.Z);

    private static async Task<int> Drift(SceneTree tree, WreckBody wreck)
    {
        var frame = 0;
        for (; frame < MostFrames && wreck.Damage.Crushed == 0; frame++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
        return frame;
    }

    private StaticBody3D RockAhead(WreckBody wreck)
    {
        var front = FrontOf(wreck);
        var rock = AddRock(front + Vector3.Back * (RockRadius + ApproachGap));
        var gap = rock.GlobalPosition.Z - front.Z - RockRadius;
        SmokeChecks.ExpectAbove(gap, 10f, "the empty space ahead of the actual collision hull");
        GD.Print($"TOW CRUSH: clear gap {gap} m");
        return rock;
    }

    // The ring's grains sit on their own physics layer, which only a wreck in tow bumps into.
    private StaticBody3D AddRock(Vector3 at)
    {
        var rock = new StaticBody3D { CollisionLayer = PhysicsLayers.Grain, CollisionMask = 0 };
        rock.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = RockRadius } });
        Hangar.Ring.AddChild(rock);
        rock.GlobalPosition = at;
        return rock;
    }
}

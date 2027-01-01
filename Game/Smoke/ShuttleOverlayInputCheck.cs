using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>Compares real fixed-tick shuttle physics under an open map with and without hidden controls.</summary>
internal static class ShuttleOverlayInputCheck
{
    private const int Ticks = 60;
    private readonly record struct Sample(Vector3 Position, Vector3 Velocity, Quaternion Facing, int CollisionTicks);

    internal static async Task Compare(BreakingBay bay, SceneTree tree)
    {
        var craft = bay.GetNode<ShuttleCraft>("Shuttle");
        var ring = bay.GetNode<Node3D>("Ring");
        var start = ring.GlobalPosition + new Vector3(0, 1000, 0);
        // A real physics obstacle in empty space, not a mock collision handler.
        var wall = new StaticBody3D { CollisionLayer = craft.CollisionMask };
        wall.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(2, 20, 20) } });
        bay.AddChild(wall);
        wall.GlobalPosition = start + new Vector3(8, 0, 0);
        await SmokeChecks.PhysicsFrames(tree, 2);

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        var neutral = await Observe(bay, tree, start);
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        Input.ActionPress("thrust_forward");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        Input.ActionPress("roll_left");
        Input.ActionPress(UiActions.FieldStrip);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var hidden = await Observe(bay, tree, start);
        await CloseAndRearm(tree, craft);
        wall.QueueFree();
        ExpectSame(neutral, hidden);
        SmokeChecks.ExpectEqual(bay.GetNode<ShuttleHangar>("ShuttleHangar").State, ShuttleState.Flying,
            "hidden launch/land action cannot change flight");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "map Escape restores input");
    }

    private static async Task CloseAndRearm(SceneTree tree, ShuttleCraft craft)
    {
        var velocity = craft.Velocity;
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.PhysicsFrames(tree, 4);
        SmokeChecks.ExpectBelow((craft.Velocity - velocity).Length(), 0.001f, "stale held shuttle thrust after Escape");
        Input.ActionRelease("thrust_forward");
        Input.ActionRelease("roll_left");
        Input.ActionRelease(UiActions.FieldStrip);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Hold(tree, "thrust_forward", 3);
        SmokeChecks.ExpectAbove((craft.Velocity - velocity).Length(), 0.001f, "fresh deliberate shuttle thrust");
    }

    private static async Task<Sample> Observe(BreakingBay bay, SceneTree tree, Vector3 start)
    {
        var craft = bay.GetNode<ShuttleCraft>("Shuttle");
        craft.Place(start, start + Vector3.Forward, ShuttleState.Flying);
        craft.Velocity = new Vector3(12, 0, -1);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var markerBefore = ShuttleMark(bay);
        var collisions = 0;
        for (var tick = 0; tick < Ticks; tick++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
            if (craft.GetSlideCollisionCount() > 0)
            {
                collisions++;
            }
        }

        var markerAfter = ShuttleMark(bay);
        var relative = craft.GlobalPosition - bay.GetNode<Node3D>("Ring").GlobalPosition;
        SmokeChecks.ExpectAbove((markerAfter - markerBefore).Length(), 1,
            "the live shuttle marker drifts under the map");
        SmokeChecks.ExpectBelow((markerAfter - new System.Numerics.Vector2(relative.X, relative.Z)).Length(), 0.3f,
            "the live shuttle marker follows the actual position");
        SmokeChecks.ExpectAbove(collisions, 0, "the actual slide collision ticks behind the map");
        return new Sample(craft.GlobalPosition, craft.Velocity, craft.Quaternion, collisions);
    }

    private static System.Numerics.Vector2 ShuttleMark(BreakingBay bay) =>
        bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Shuttle).At;

    private static void ExpectSame(Sample neutral, Sample hidden)
    {
        SmokeChecks.ExpectBelow((neutral.Position - hidden.Position).Length(), 0.01f, "neutral versus held position");
        SmokeChecks.ExpectBelow((neutral.Velocity - hidden.Velocity).Length(), 0.01f, "neutral versus held velocity");
        SmokeChecks.ExpectEqual(neutral.Facing.IsEqualApprox(hidden.Facing), true, "neutral versus held orientation");
        SmokeChecks.ExpectEqual(neutral.CollisionTicks, hidden.CollisionTicks, "neutral versus held collision ticks");
        GD.Print($"SHUTTLE OVERLAY: {Ticks} ticks, neutral={neutral}, held={hidden}");
    }
}

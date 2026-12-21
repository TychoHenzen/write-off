using Godot;

namespace WriteOff.Game.Common;

/// <summary>Sets a kinematic body down somewhere new.</summary>
public static class Teleport
{
    // Jolt moves a kinematic body to a transform set on it by sweeping it there over one physics step, which flings
    // aside whatever lies on the way at thousands of metres a second. Out of the physics space the body takes the
    // new transform as it is, so the body leaves the space for the move and is set down where it lands.
    /// <summary>Moves <paramref name="body"/> to <paramref name="to"/> without sweeping through anything.</summary>
    public static void Body(CollisionObject3D body, Transform3D to)
    {
        var space = PhysicsServer3D.BodyGetSpace(body.GetRid());
        PhysicsServer3D.BodySetSpace(body.GetRid(), new Rid());
        PhysicsServer3D.BodySetState(body.GetRid(), PhysicsServer3D.BodyState.Transform, to);
        PhysicsServer3D.BodySetSpace(body.GetRid(), space);
        body.GlobalTransform = to;
    }
}

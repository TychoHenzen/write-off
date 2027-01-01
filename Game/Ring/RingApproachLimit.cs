using Godot;

namespace WriteOff.Game.Ring;

/// <summary>Limits only inward shuttle travel at the unfinished ring's safe approach boundary.</summary>
public static class RingApproachLimit
{
    public static Vector3 Constrain(Vector3 offset, Vector3 velocity, float allowedInwardSpeed)
    {
        var distance = offset.Length();
        if (distance == 0)
        {
            return velocity;
        }

        var outward = offset / distance;
        var inward = -velocity.Dot(outward);
        return inward > allowedInwardSpeed ? velocity + (outward * (inward - allowedInwardSpeed)) : velocity;
    }
}

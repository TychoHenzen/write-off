using Godot;

namespace WriteOff.Game.Ring;

/// <summary>Limits only inward shuttle travel at the unfinished ring's safe approach boundary.</summary>
public static class RingApproachLimit
{
    public static Vector3 Constrain(Vector3 offset, Vector3 velocity, float radius, double delta)
    {
        var distance = offset.Length();
        if (distance == 0 || delta <= 0)
        {
            return velocity;
        }

        var outward = offset / distance;
        var inward = -velocity.Dot(outward);
        var allowed = Mathf.Max(0, (distance - radius) / (float)delta);
        return inward > allowed ? velocity + (outward * (inward - allowed)) : velocity;
    }
}

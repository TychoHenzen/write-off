using System;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The way one cut part travels from the wreck to its slot, in the net's frame, as the pilot sees it. The first leg
/// carries the part across the window to a point over the net, and it arrives over the net's far wall, so no wall
/// hides it. The second leg lowers it into its slot. Seen from the pilot's eye the first leg is a straight line.
/// </summary>
public sealed class FlightPath
{
    // The share of the flight that the first leg takes. The rest is the lowering.
    private const double Crossing = 0.75;

    // Where a part may start as the pilot sees it, in radians: no further to the side than Reach, and no lower than
    // Low or higher than High above the horizon. That is inside the cockpit's window, and above its dashboard and nose.
    // ASSUMPTION: the camera's 80 degree view and the dashboard's top edge, 10 degrees down, stay as built.
    private const float Reach = 0.6f;
    private const float Low = -0.08f;
    private const float High = 0.4f;

    private readonly Vector3 _eye;
    private readonly Vector3 _slot;
    private readonly Vector3 _over;
    private readonly Vector3 _aim;
    private readonly Vector3 _land;
    private readonly float _far;
    private readonly float _near;

    /// <summary>
    /// Plans the flight of a part from <paramref name="start"/> to <paramref name="slot"/>, as seen from
    /// <paramref name="eye"/>, the pilot's eye, whose forward is its -z.
    /// </summary>
    public FlightPath(Transform3D eye, Vector3 start, Vector3 slot)
    {
        _eye = eye.Origin;
        _slot = slot;
        _over = new Vector3(slot.X, NetFrame.Bounds.End.Y + NetFrame.Cell, slot.Z);
        _aim = Visible(eye, start);
        _land = (_over - _eye).Normalized();
        _far = start.DistanceTo(_eye);
        _near = _over.DistanceTo(_eye);
    }

    /// <summary>How long the flight takes, in seconds.</summary>
    public required double Seconds { get; init; }

    /// <summary>How far through its flight a part is at <paramref name="age"/> seconds, from 0 to 1.</summary>
    public float Along(double age) => (float)Math.Clamp(age / Seconds, 0, 1);

    /// <summary>How far <paramref name="point"/> is from the pilot's eye, in metres.</summary>
    public float Distance(Vector3 point) => point.DistanceTo(_eye);

    /// <summary>Where the part's middle is at <paramref name="age"/> seconds of its flight.</summary>
    public Vector3 At(double age)
    {
        var along = Along(age);
        return along < Crossing
            ? Cross(Ease((float)(along / Crossing)))
            : _over.Lerp(_slot, Ease((float)((along - Crossing) / (1 - Crossing))));
    }

    /// <summary>Eases from 0 to 1 and back to rest.</summary>
    public static float Ease(float along) => Mathf.SmoothStep(0, 1, along);

    // Where the part is on the first leg: its direction from the eye turns and its distance from the eye closes.
    private Vector3 Cross(float along) =>
        _eye + (_aim.Slerp(_land, along) * Mathf.Lerp(_far, _near, along));

    // The direction from the eye of a start, kept in the part of the window that shows: a part cut off outside it, such
    // as one behind the dashboard, starts its flight at the edge of it.
    private static Vector3 Visible(Transform3D eye, Vector3 start)
    {
        var local = eye.Basis.Inverse() * (start - eye.Origin);
        var side = Math.Clamp(Mathf.Atan2(local.X, -local.Z), -Reach, Reach);
        var rise = Math.Clamp(Mathf.Atan2(local.Y, new Vector2(local.X, local.Z).Length()), Low, High);
        var flat = Mathf.Cos(rise);
        return eye.Basis * new Vector3(flat * Mathf.Sin(side), Mathf.Sin(rise), -flat * Mathf.Cos(side));
    }
}

using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Story;

/// <summary>Where the shuttle flies in the ring, which wrecks lie there, and the status line of a place.</summary>
public sealed class ShuttleTrack(BreakingBay bay)
{
    private readonly ShuttleCraft _craft = bay.GetNode<ShuttleCraft>("Shuttle");
    private readonly ShuttleHangar _hangar = bay.GetNode<ShuttleHangar>("ShuttleHangar");
    private readonly ShuttleHud _cockpit = bay.GetNode<ShuttleHud>("ShuttleHud");
    private readonly RingField _ring = bay.GetNode<RingField>("Ring");

    /// <summary>Whether the shuttle is out in the ring with the player at the controls.</summary>
    public bool Flying => _hangar.State == ShuttleState.Flying;

    /// <summary>Where the shuttle is, in metres from the ring's origin.</summary>
    public System.Numerics.Vector3 InRing => (_craft.GlobalPosition - _ring.GlobalPosition).ToNumerics();
    public float HeadingRadians => Mathf.Atan2(-_craft.GlobalBasis.Z.X, _craft.GlobalBasis.Z.Z);
    public MapMark? Waypoint { get; private set; }

    /// <summary>
    /// The wrecks adrift now: those the ring holds, where they have drifted to, once the shuttle has flown out, and
    /// before that those the data files set in it.
    /// </summary>
    public IReadOnlyList<AdriftWreck> Adrift(RingLayout layout, StoryWorld world) => _ring.IsBuilt
        ? [.. _ring.Bodies.Select(body => new AdriftWreck(body.Seed, Within(body.Middle)))]
        : RingMap.InFiles(layout, world);

    private System.Numerics.Vector3 Within(Vector3 world) => (world - _ring.GlobalPosition).ToNumerics();

    /// <summary>Has the status line say the shuttle is near <paramref name="place"/>, or nothing when null.</summary>
    public void Name(string? place) => _cockpit.StatusTail = place is null ? "" : $"    near {place}";

    public void SetWaypoint(MapMark? waypoint) => Waypoint = waypoint;

    public void RefreshWaypoint(MapMark? waypoint)
    {
        Waypoint = waypoint;
        if (waypoint is not { } target || !Flying)
        {
            _cockpit.Waypoint = "";
            return;
        }

        var targetPosition = new Vector3(target.At.X, 0, target.At.Y);
        var offset = targetPosition - new Vector3(InRing.X, 0, InRing.Z);
        var direction = offset.Normalized();
        var forward = -_craft.GlobalBasis.Z;
        var bearing = Mathf.RadToDeg(Mathf.Atan2(_craft.GlobalBasis.X.Dot(direction), forward.Dot(direction)));
        _cockpit.Waypoint = $"{target.Label}  {offset.Length():0} m  {bearing:+0;-0;0} deg";
    }
}

using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>Where a dock check puts the ring's wreck and the shuttle before the release.</summary>
public static class DockStage
{
    /// <summary>
    /// The wreck's middle sits still in the middle of the capture zone, and the shuttle sits above it at the distance
    /// the beam holds a wreck, looking down at it.
    /// </summary>
    public static void SetDown(BreakingBay bay, ShuttleHangar hangar, WreckBody wreck)
    {
        var towing = DataFiles.Load<TowTunables>("towing.json");
        var zone = bay.ToGlobal(DataFiles.Load<BayLayout>("bay.json").CaptureZone.Center.ToGodot());
        var moved = wreck.GlobalTransform with { Origin = wreck.GlobalPosition + (zone - wreck.Middle) };
        Teleport.Body(wreck, moved);
        wreck.LinearVelocity = Vector3.Zero;
        wreck.AngularVelocity = Vector3.Zero;
        hangar.Craft.Place(zone + (Vector3.Up * towing.HoldDistance), zone, ShuttleState.Flying);
    }
}

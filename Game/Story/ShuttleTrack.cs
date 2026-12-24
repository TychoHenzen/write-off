using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Story;

/// <summary>Where the shuttle flies in the ring, and the status line that names a place near it.</summary>
public sealed class ShuttleTrack(BreakingBay bay)
{
    private readonly ShuttleCraft _craft = bay.GetNode<ShuttleCraft>("Shuttle");
    private readonly ShuttleHangar _hangar = bay.GetNode<ShuttleHangar>("ShuttleHangar");
    private readonly ShuttleHud _cockpit = bay.GetNode<ShuttleHud>("ShuttleHud");
    private readonly Node3D _ring = bay.GetNode<Node3D>("Ring");

    /// <summary>Whether the shuttle is out in the ring with the player at the controls.</summary>
    public bool Flying => _hangar.State == ShuttleState.Flying;

    /// <summary>Where the shuttle is, in metres from the ring's origin.</summary>
    public System.Numerics.Vector3 InRing => (_craft.GlobalPosition - _ring.GlobalPosition).ToNumerics();

    /// <summary>Has the status line say the shuttle is near <paramref name="place"/>, or nothing when null.</summary>
    public void Name(string? place) => _cockpit.StatusTail = place is null ? "" : $"    near {place}";
}

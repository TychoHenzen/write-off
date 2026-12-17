using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>What the field strip asks of a wreck's parts: where one is, and taking one off whole.</summary>
public static class WreckParts
{
    /// <summary>Where the middle of the part <paramref name="part"/> is, in the world.</summary>
    public static Vector3 PartPoint(this WreckBody wreck, string part) =>
        wreck.ToGlobal(PartNodes.MeshOf(wreck, new PartId(part)).GetAabb().GetCenter());

    /// <summary>
    /// Takes the part <paramref name="part"/> off the wreck: its shape leaves the body, and its mesh, which the caller
    /// takes over, stays where it is in the world until the caller moves it to another node.
    /// </summary>
    public static MeshInstance3D Detach(this WreckBody wreck, string part)
    {
        wreck.GetNode(part).QueueFree();
        return PartNodes.MeshOf(wreck, new PartId(part));
    }
}

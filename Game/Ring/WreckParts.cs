using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>What the field strip asks of a wreck's parts: where one is, and taking one off whole.</summary>
public static class WreckParts
{
    /// <summary>Where the middle of the part <paramref name="part"/> of the wreck is, in the world.</summary>
    public static Vector3 PointOf(WreckBody wreck, string part) =>
        wreck.ToGlobal(wreck.RenderBatches.BoundsOf(new PartId(part)).GetCenter());

    /// <summary>
    /// Takes the part <paramref name="part"/> off <paramref name="wreck"/>: its shape leaves the body, and its mesh,
    /// which the caller takes over, stays where it is in the world until the caller moves it to another node.
    /// </summary>
    public static MeshInstance3D Detach(WreckBody wreck, string part)
    {
        wreck.RenderBatches.Release(new PartId(part));
        wreck.GetNode(part).QueueFree();
        return PartNodes.MeshOf(wreck, new PartId(part));
    }
}

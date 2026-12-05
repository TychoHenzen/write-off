using System.Collections.Generic;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Builds the invisible fence where the bay's walls used to stand: one static body with a box shape per slab and
/// nothing to see. It keeps loose pieces from drifting off into space, while the suit flies through it.
/// </summary>
public static class BayFence
{
    public static StaticBody3D Build(IEnumerable<Box> slabs)
    {
        var fence = new StaticBody3D { Name = "Fence", CollisionLayer = PhysicsLayers.Fence, CollisionMask = 0 };
        foreach (var slab in slabs)
        {
            var shape = new BoxShape3D { Size = slab.Size.ToGodot() };
            fence.AddChild(new CollisionShape3D { Shape = shape, Position = slab.Center.ToGodot() });
        }

        return fence;
    }
}

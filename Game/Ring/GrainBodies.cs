using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>
/// The grains' bodies: one fixed body that holds a sphere for every grain, as wide as the grain is across on average.
/// A wreck in tow bumps into them, and nothing else does.
/// </summary>
public static class GrainBodies
{
    // Three axes, and half of each diameter is a radius.
    private const float AxesAndHalves = 6;

    /// <summary>The body of <paramref name="grains"/>, in the ring's frame.</summary>
    public static StaticBody3D Of(IReadOnlyList<Grain> grains)
    {
        var body = new StaticBody3D { Name = "Grains", CollisionLayer = PhysicsLayers.Grain, CollisionMask = 0 };
        foreach (var grain in grains)
        {
            var radius = (grain.Size.X + grain.Size.Y + grain.Size.Z) / AxesAndHalves;
            body.AddChild(new CollisionShape3D
            {
                Shape = new SphereShape3D { Radius = radius },
                Position = grain.Position.ToGodot(),
            });
        }

        return body;
    }
}

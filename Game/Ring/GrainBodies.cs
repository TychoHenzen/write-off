using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    private const int GrainsPerBody = 64;
    private const int ShapesPerFrame = 64;

    /// <summary>Adds grain collisions in spatial groups without blocking a frame on the full ring.</summary>
    public static async Task AddTo(Node3D ring, IReadOnlyList<Grain> grains)
    {
        var cellCount = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(grains.Count / (double)GrainsPerBody)));
        var minX = grains.Min(grain => grain.Position.X);
        var maxX = grains.Max(grain => grain.Position.X);
        var minZ = grains.Min(grain => grain.Position.Z);
        var maxZ = grains.Max(grain => grain.Position.Z);
        var width = Math.Max(maxX - minX, float.Epsilon);
        var depth = Math.Max(maxZ - minZ, float.Epsilon);
        var groups = grains.GroupBy(grain => new Vector2I(
            Cell(grain.Position.X, minX, width, cellCount),
            Cell(grain.Position.Z, minZ, depth, cellCount)));

        foreach (var group in groups.OrderBy(group => group.Key.X).ThenBy(group => group.Key.Y))
        {
            var origin = new Vector3(
                minX + (group.Key.X + 0.5f) * width / cellCount,
                0,
                minZ + (group.Key.Y + 0.5f) * depth / cellCount);
            var body = new StaticBody3D
            {
                Name = $"Grains-{group.Key.X}-{group.Key.Y}",
                Position = origin,
                CollisionLayer = PhysicsLayers.Grain,
                CollisionMask = 0,
            };
            ring.AddChild(body);
            var shapesAdded = 0;
            foreach (var grain in group)
            {
                body.AddChild(new CollisionShape3D
                {
                    Shape = new SphereShape3D { Radius = Radius(grain) },
                    Position = grain.Position.ToGodot() - origin,
                });
                shapesAdded++;
                if (shapesAdded == ShapesPerFrame)
                {
                    shapesAdded = 0;
                    await ring.ToSignal(ring.GetTree(), SceneTree.SignalName.ProcessFrame);
                }
            }

            if (shapesAdded > 0)
            {
                await ring.ToSignal(ring.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
    }

    private static int Cell(float value, float minimum, float span, int count) =>
        Math.Min((int)((value - minimum) / span * count), count - 1);

    private static float Radius(Grain grain) =>
        (grain.Size.X + grain.Size.Y + grain.Size.Z) / AxesAndHalves;
}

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
        var grid = Grid.Of(grains);
        var groups = grains.GroupBy(grain => grid.Cell(grain.Position));

        foreach (var group in groups.OrderBy(group => group.Key.X).ThenBy(group => group.Key.Y))
        {
            await AddGroup(ring, group, grid);
        }
    }

    private static async Task AddGroup(
        Node3D ring,
        IGrouping<Vector2I, Grain> group,
        Grid grid)
    {
        var origin = grid.Origin(group.Key);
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

    private readonly record struct Grid(float MinX, float MinZ, float Width, float Depth, int Cells)
    {
        public static Grid Of(IReadOnlyList<Grain> grains)
        {
            var minX = grains.Min(grain => grain.Position.X);
            var minZ = grains.Min(grain => grain.Position.Z);
            var width = Math.Max(grains.Max(grain => grain.Position.X) - minX, float.Epsilon);
            var depth = Math.Max(grains.Max(grain => grain.Position.Z) - minZ, float.Epsilon);
            var cells = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(grains.Count / (double)GrainsPerBody)));
            return new Grid(minX, minZ, width, depth, cells);
        }

        public Vector2I Cell(System.Numerics.Vector3 position) =>
            new(Cell(position.X, MinX, Width), Cell(position.Z, MinZ, Depth));

        public Vector3 Origin(Vector2I cell) => new(
            MinX + (cell.X + 0.5f) * Width / Cells,
            0,
            MinZ + (cell.Y + 0.5f) * Depth / Cells);

        private int Cell(float value, float minimum, float span) =>
            Math.Min((int)((value - minimum) / span * Cells), Cells - 1);
    }

    private static float Radius(Grain grain) =>
        (grain.Size.X + grain.Size.Y + grain.Size.Z) / AxesAndHalves;
}

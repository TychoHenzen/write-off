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
        var groups = grains.GroupBy(grain => Cell(grain.Position, grid));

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
        var origin = Origin(group.Key, grid);
        var body = new StaticBody3D
        {
            Name = $"Grains-{group.Key.X}-{group.Key.Y}",
            Position = origin,
            CollisionLayer = PhysicsLayers.Grain,
            CollisionMask = 0,
        };
        ring.AddChild(body);
        var shapesAdded = await AddShapes(group, new ShapeBatch(ring, body, origin));
        if (shapesAdded > 0)
        {
            await ring.ToSignal(ring.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }

    private static async Task<int> AddShapes(
        IGrouping<Vector2I, Grain> group,
        ShapeBatch batch)
    {
        var shapesAdded = 0;
        foreach (var grain in group)
        {
            batch.Body.AddChild(new CollisionShape3D
            {
                Shape = new SphereShape3D { Radius = Radius(grain) },
                Position = grain.Position.ToGodot() - batch.Origin,
            });
            shapesAdded++;
            if (shapesAdded == ShapesPerFrame)
            {
                shapesAdded = 0;
                await batch.Ring.ToSignal(batch.Ring.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }

        return shapesAdded;
    }

    private readonly record struct Axis(float Minimum, float Span, int Cells);
    private readonly record struct Grid(Axis X, Axis Z)
    {
        public static Grid Of(IReadOnlyList<Grain> grains)
        {
            var minX = grains.Min(grain => grain.Position.X);
            var minZ = grains.Min(grain => grain.Position.Z);
            var width = Math.Max(grains.Max(grain => grain.Position.X) - minX, float.Epsilon);
            var depth = Math.Max(grains.Max(grain => grain.Position.Z) - minZ, float.Epsilon);
            var cells = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(grains.Count / (double)GrainsPerBody)));
            return new Grid(new Axis(minX, width, cells), new Axis(minZ, depth, cells));
        }
    }

    private readonly record struct ShapeBatch(Node3D Ring, StaticBody3D Body, Vector3 Origin);

    private static Vector2I Cell(System.Numerics.Vector3 position, Grid grid) =>
        new(Cell(position.X, grid.X), Cell(position.Z, grid.Z));

    private static int Cell(float value, Axis axis) =>
        Math.Min((int)((value - axis.Minimum) / axis.Span * axis.Cells), axis.Cells - 1);

    private static Vector3 Origin(Vector2I cell, Grid grid) => new(
        grid.X.Minimum + (cell.X + 0.5f) * grid.X.Span / grid.X.Cells,
        0,
        grid.Z.Minimum + (cell.Y + 0.5f) * grid.Z.Span / grid.Z.Cells);

    private static float Radius(Grain grain) =>
        (grain.Size.X + grain.Size.Y + grain.Size.Z) / AxesAndHalves;
}

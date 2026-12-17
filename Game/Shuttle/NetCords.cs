using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The cords of the cargo net as one mesh: a thick rim along the twelve edges of the net's box, and a mesh of thin
/// crossing cords over the floor, the two sides and the far wall. The side toward the pilot and the top stay open, so
/// the load shows.
/// </summary>
public static class NetCords
{
    // How thick the rim and the cords of the mesh are, and how far apart the cords of the mesh run, in metres.
    private const float Rim = 0.07f;
    private const float Pitch = 0.28f;

    // The bit of a corner's number that is the axis an edge runs along.
    private static readonly int[] Axes = [1, 2, 4];

    /// <summary>The cords as one mesh, each a stretched unit box in <paramref name="material"/>.</summary>
    public static MultiMeshInstance3D Build(Material material)
    {
        var cords = Edges().Concat(Walls()).ToList();
        var boxes = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            Mesh = new BoxMesh { Size = Vector3.One, Material = material },
            InstanceCount = cords.Count,
            CustomAabb = NetFrame.Bounds,
        };
        for (var index = 0; index < cords.Count; index++)
        {
            boxes.SetInstanceTransform(index, cords[index]);
        }

        return new MultiMeshInstance3D { Name = "Cords", Multimesh = boxes };
    }

    // The twelve edges of the box: each pair of corners that differ along one axis.
    private static IEnumerable<Transform3D> Edges() =>
        Enumerable.Range(0, 8).SelectMany(corner => Axes
            .Where(bit => (corner & bit) == 0)
            .Select(bit => Line(Corner(corner), Corner(corner | bit) - Corner(corner), Rim)));

    private static IEnumerable<Transform3D> Walls()
    {
        var (width, depth, height) = (NetFrame.Width, NetFrame.Depth, NetFrame.Height);
        var low = NetFrame.Bounds.Position;
        var right = low + new Vector3(width, 0, 0);
        return Wall(low, new(width, 0, 0), new(0, height, 0))
            .Concat(Wall(low, new(0, 0, depth), new(0, height, 0)))
            .Concat(Wall(right, new(0, 0, depth), new(0, height, 0)))
            .Concat(Wall(low, new(width, 0, 0), new(0, 0, depth)));
    }

    // A grid of cords over the wall that runs from corner along across and up: a cord along each, evenly spaced.
    private static IEnumerable<Transform3D> Wall(Vector3 corner, Vector3 across, Vector3 up)
    {
        var columns = Intervals(across);
        var rows = Intervals(up);
        var uprights = Enumerable.Range(0, columns + 1)
            .Select(column => Line(corner + (across * (column / (float)columns)), up, NetFrame.Cord));
        var rungs = Enumerable.Range(0, rows + 1)
            .Select(row => Line(corner + (up * (row / (float)rows)), across, NetFrame.Cord));
        return uprights.Concat(rungs);
    }

    private static int Intervals(Vector3 length) => Math.Max(1, (int)Math.Round(length.Length() / Pitch));

    private static Vector3 Corner(int index) => NetFrame.Bounds.GetEndpoint(index);

    // A cord that runs from start along the vector, as a stretched unit box of the given thickness.
    private static Transform3D Line(Vector3 start, Vector3 along, float thickness) =>
        new(Basis.FromScale(along.Abs().Max(Vector3.One * thickness)), start + (along / 2));
}

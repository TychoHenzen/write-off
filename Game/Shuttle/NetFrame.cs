using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shape of the shuttle's cargo net, in its own frame with the origin at the middle of its floor: a floor of cords,
/// four posts, and two rims of cord round the top and the middle. Parts rest on the floor in a grid of slots.
/// </summary>
public static class NetFrame
{
    /// <summary>How wide a slot is, in metres, which is as big as a part may be in the net.</summary>
    public const float Cell = 0.3f;

    private const int Across = 3;
    private const int Layers = 2;
    private const float Margin = 0.09f;
    private const float Height = 0.7f;
    private const float Cord = 0.035f;
    private const float Width = (Across * Cell) + (2 * Margin);

    /// <summary>The box the net fills, in its own frame.</summary>
    public static Aabb Bounds { get; } = new(new Vector3(-Width / 2, 0, -Width / 2), new Vector3(Width, Height, Width));

    /// <summary>The cords of the net as one mesh, each a stretched unit box in <paramref name="material"/>.</summary>
    public static MultiMeshInstance3D Build(Material material)
    {
        var cords = Floor().Concat(Posts()).Concat(Rims()).ToList();
        var boxes = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            Mesh = new BoxMesh { Size = Vector3.One, Material = material },
            InstanceCount = cords.Count,
            CustomAabb = Bounds,
        };
        for (var index = 0; index < cords.Count; index++)
        {
            boxes.SetInstanceTransform(index, cords[index]);
        }

        return new MultiMeshInstance3D { Name = "Cords", Multimesh = boxes };
    }

    /// <summary>The middle of the <paramref name="index"/>th slot, in the net's frame.</summary>
    public static Vector3 SlotOf(int index)
    {
        var slot = index % (Across * Across * Layers);
        var column = slot % Across;
        var row = slot / Across % Across;
        var layer = slot / (Across * Across);
        var corner = new Vector3((-Width / 2) + Margin, Cord, (-Width / 2) + Margin);
        return corner + (new Vector3(column + 0.5f, layer + 0.5f, row + 0.5f) * Cell);
    }

    private static IEnumerable<Transform3D> Floor() =>
        Enumerable.Range(0, Across + 1).SelectMany(line =>
        {
            var at = (-Width / 2) + (line * Width / Across);
            return new[] { Rod(new(0, 0, at), new(Width, Cord, Cord)), Rod(new(at, 0, 0), new(Cord, Cord, Width)) };
        });

    private static IEnumerable<Transform3D> Posts() =>
        Corners().Select(corner => Rod(corner + new Vector3(0, Height / 2, 0), new(Cord, Height, Cord)));

    private static IEnumerable<Transform3D> Rims() =>
        new[] { Height / 2, Height }.SelectMany(height => new[] { -1, 1 }.SelectMany(side => new[]
        {
            Rod(new(0, height, side * Width / 2), new(Width, Cord, Cord)),
            Rod(new(side * Width / 2, height, 0), new(Cord, Cord, Width)),
        }));

    private static IEnumerable<Vector3> Corners() =>
        new[] { -1, 1 }.SelectMany(x => new[] { -1, 1 }.Select(z => new Vector3(x, 0, z) * (Width / 2)));

    private static Transform3D Rod(Vector3 centre, Vector3 size) => new(Basis.FromScale(size), centre);
}

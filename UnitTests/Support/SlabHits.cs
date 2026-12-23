using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Whether a slab of a skin cuts into a box, by the separating axis test of a prism and a box.</summary>
internal static class SlabHits
{
    // In metres: the depth the two may share before it counts, so that parts which only touch do not.
    private const float Touch = 0.005f;

    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

    public static bool Cut(PartDefinition slab, PartDefinition box)
    {
        var prism = slab.Slab!.ToPrism(0);
        var shape = prism.Corners();
        var cube = Prism.FromBox(box.Center, box.Size).Corners();
        var count = prism.Outline.Corners.Count;
        var edges = shape.Take(count).Select((corner, at) => shape[(at + 1) % count] - corner)
            .Append(prism.Normal);
        var crossed = edges.SelectMany(edge => Axes.Select(axis => Vector3.Cross(edge, axis)));
        return Axes.Append(prism.Normal).Concat(crossed).Where(axis => axis.LengthSquared() > 1e-8f)
            .All(axis => Overlaps(Vector3.Normalize(axis), shape, cube));
    }

    private static bool Overlaps(Vector3 axis, IReadOnlyList<Vector3> first, IReadOnlyList<Vector3> second)
    {
        var a = first.Select(point => Vector3.Dot(point, axis)).ToList();
        var b = second.Select(point => Vector3.Dot(point, axis)).ToList();
        return MathF.Min(a.Max(), b.Max()) - MathF.Max(a.Min(), b.Min()) > Touch;
    }
}

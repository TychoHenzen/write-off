using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// The shape of every part: a convex outline in the plane spanned by <see cref="U"/> and <see cref="V"/>, extruded
/// through <see cref="Thickness"/> centered on that plane. Positions are in metres in the ship's frame.
/// </summary>
public sealed record Prism
{
    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

    /// <summary>Where the outline's origin sits, halfway through the thickness.</summary>
    public required Vector3 Origin { get; init; }

    /// <summary>The unit direction of the outline's X axis.</summary>
    public required Vector3 U { get; init; }

    /// <summary>The unit direction of the outline's Y axis, at right angles to <see cref="U"/>.</summary>
    public required Vector3 V { get; init; }

    public required ConvexOutline Outline { get; init; }

    /// <summary>The extent along <see cref="Normal"/>, in metres.</summary>
    public required float Thickness { get; init; }

    public Vector3 Normal => Vector3.Cross(U, V);

    /// <summary>The centre of the prism's volume.</summary>
    public Vector3 Centroid => Origin + (U * Outline.Centroid.X) + (V * Outline.Centroid.Y);

    /// <summary>
    /// A box as a prism. The box's thinnest axis becomes the thickness, so a panel's outline is its face.
    /// </summary>
    public static Prism FromBox(Vector3 center, Vector3 size)
    {
        var normal = size.X <= size.Y && size.X <= size.Z ? 0 : size.Y <= size.Z ? 1 : Axes.Length - 1;
        var u = (normal + 1) % Axes.Length;
        var v = (normal + Axes.Length - 1) % Axes.Length;
        return new Prism
        {
            Origin = center,
            U = Axes[u],
            V = Axes[v],
            Outline = ConvexOutline.Rectangle(new Vector2(size[u], size[v])),
            Thickness = size[normal],
        };
    }

    /// <summary>Every corner: the outline at the back face, then the outline at the front face.</summary>
    public IReadOnlyList<Vector3> Corners() => [.. Ring(-Thickness / 2), .. Ring(Thickness / 2)];

    /// <summary>The back face, the front face, then one side face per outline edge.</summary>
    public IReadOnlyList<PrismFace> Faces()
    {
        var back = Ring(-Thickness / 2);
        var front = Ring(Thickness / 2);
        var sides = Enumerable.Range(0, back.Count).Select(index => Side(back, front, index));
        return [new PrismFace(-Normal, back.AsEnumerable().Reverse().ToList()), new PrismFace(Normal, front), .. sides];
    }

    /// <summary>The smallest axis-aligned box that holds the prism.</summary>
    public Box Bounds()
    {
        var corners = Corners();
        var min = corners.Aggregate(Vector3.Min);
        var max = corners.Aggregate(Vector3.Max);
        return new Box((min + max) / 2, max - min);
    }

    /// <summary>How far <paramref name="point"/> lies outside the prism, in metres, or 0 when it is inside.</summary>
    public float DistanceTo(Vector3 point)
    {
        var offset = point - Origin;
        var across = Outline.DistanceTo(new Vector2(Vector3.Dot(offset, U), Vector3.Dot(offset, V)));
        var through = MathF.Max(0, MathF.Abs(Vector3.Dot(offset, Normal)) - (Thickness / 2));
        return MathF.Sqrt((across * across) + (through * through));
    }

    // ASSUMPTION: a point on the rim, which is on neither face, takes the face it lies nearer to.
    /// <summary>The depth along the normal, in metres, of the face toward <paramref name="point"/>.</summary>
    internal float FaceDepthToward(Vector3 point) => MathF.CopySign(Thickness / 2, Vector3.Dot(point - Origin, Normal));

    /// <summary>The point at <paramref name="corner"/>, <paramref name="depth"/> metres along the normal.</summary>
    internal Vector3 At(Vector2 corner, float depth) => Origin + (U * corner.X) + (V * corner.Y) + (Normal * depth);

    private List<Vector3> Ring(float depth) => Outline.Corners.Select(corner => At(corner, depth)).ToList();

    private PrismFace Side(List<Vector3> back, List<Vector3> front, int index)
    {
        var next = (index + 1) % back.Count;
        var edge = back[next] - back[index];
        return new PrismFace(
            Vector3.Normalize(Vector3.Cross(edge, Normal)),
            [back[index], back[next], front[next], front[index]]);
    }
}

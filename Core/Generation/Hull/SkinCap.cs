using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Closes a run's skin at both ends: the nose's tip with a plate, the stern's end with a fan.</summary>
internal static class SkinCap
{
    public static void Nose(Skinning ctx, string id, Band first)
    {
        var tip = first.From;
        SkinSlabs.Add(ctx, new SkinSlab(id, [.. Enumerable.Range(0, tip.Count).Reverse().Select(tip.Corner)]));
        for (var at = 0; at < tip.Count; at++)
        {
            SkinBolts.Weld(ctx, new SkinBolts.Seam(id, first.Slabs[at], tip.Corner(at), tip.Corner(at + 1)));
        }
    }

    /// <summary>
    /// One plate for each edge of the stern's last ring, a triangle from the edge to the ring's middle, so that no
    /// plate of a wide stern outweighs what the grapple moves.
    /// </summary>
    public static void Stern(Skinning ctx, string id, Band last)
    {
        var tip = last.To;
        var hub = Hub(tip);
        for (var at = 0; at < tip.Count; at++)
        {
            var plate = $"{id}-{at}";
            SkinSlabs.Add(ctx, new SkinSlab(plate, [hub, tip.Corner(at), tip.Corner(at + 1)]));
            SkinBolts.Weld(ctx, new SkinBolts.Seam(plate, last.Slabs[at], tip.Corner(at), tip.Corner(at + 1)));
            var next = $"{id}-{(at + 1) % tip.Count}";
            SkinBolts.Weld(ctx, new SkinBolts.Seam(plate, next, hub, tip.Corner(at + 1)));
        }
    }

    /// <summary>The plate of the stern at <paramref name="tip"/> that <paramref name="point"/> lies on.</summary>
    public static string SternPlateAt(Station tip, string id, Vector2 point)
    {
        var plate = Enumerable.Range(0, tip.Count).MaxBy(at => Depth(Triangle.On(tip, at), point));
        return $"{id}-{plate}";
    }

    private static Vector3 Hub(Station tip) => new(tip.Centre.X, tip.Centre.Y, tip.Z);

    // How far inside the triangle the point lies, which is negative outside it.
    private static float Depth(Triangle triangle, Vector2 point) =>
        new[] { (triangle.Hub, triangle.From), (triangle.From, triangle.To), (triangle.To, triangle.Hub) }
            .Min(side => Cross(side.Item1, side.Item2, point) / Vector2.Distance(side.Item1, side.Item2));

    private static float Cross(Vector2 from, Vector2 to, Vector2 point) =>
        ((to.X - from.X) * (point.Y - from.Y)) - ((to.Y - from.Y) * (point.X - from.X));

    private readonly record struct Triangle(Vector2 Hub, Vector2 From, Vector2 To)
    {
        public static Triangle On(Station tip, int at) => new(tip.Centre, tip.Ring[at], tip.Ring[(at + 1) % tip.Count]);
    }
}

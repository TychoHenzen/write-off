using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Adds rings between two that lie far apart, so that no slab of the skin outweighs the heaviest plate of a hold, which
/// is the most the grapple moves.
/// </summary>
internal static class SkinSplit
{
    public static IReadOnlyList<Station> Of(Skinning ctx, IReadOnlyList<Station> rings) =>
        [.. rings.Zip(rings.Skip(1), (from, to) => Between(ctx, from, to)).SelectMany(each => each), rings[^1]];

    private static IEnumerable<Station> Between(Skinning ctx, Station from, Station to)
    {
        var heaviest = Enumerable.Range(0, from.Count).Max(at => Face(from, to, at)) * SkinSlabs.MassPerArea(ctx);
        var pieces = Math.Max(1, (int)MathF.Ceiling((float)heaviest / ctx.Plan.Tunables.Layout.HeaviestHoldPlate));
        return Enumerable.Range(0, pieces).Select(at => from.Between(to, (float)at / pieces));
    }

    // The area of the slab on one edge, from the cross product of its diagonals.
    private static float Face(Station from, Station to, int at) =>
        Vector3.Cross(to.Corner(at + 1) - from.Corner(at), to.Corner(at) - from.Corner(at + 1)).Length() / 2;
}

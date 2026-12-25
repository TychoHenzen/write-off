using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Finds a place on the outside of the skin, at a height on one side, to bolt a piece on.</summary>
internal static class SkinSide
{
    /// <summary>The skin's ring at one place along the ship, with the band of slabs it lies in.</summary>
    public readonly record struct Cut(Band Band, Station Skin);

    /// <summary>One place on a ring's outline: the edge it is on, the point and the way the edge faces.</summary>
    public readonly record struct Spot(int Edge, Vector2 Point, Vector2 Normal);

    /// <summary>The skin's ring at <paramref name="z"/>.</summary>
    public static Cut Section(IReadOnlyList<Band> bands, float z)
    {
        var band = bands.First(each => each.From.Z <= z && z <= each.To.Z);
        return new Cut(band, band.From.Between(band.To, (z - band.From.Z) / (band.To.Z - band.From.Z)));
    }

    // The height halfway up the module's plating, which does not move along it as the skin's own middle does.
    public static float Middle(Skinning ctx, Room room) => (room.RoofTop + ctx.Plan.FloorBottom) / 2;

    /// <summary>The place on the ring's outline at <paramref name="height"/>, on one <paramref name="side"/>.</summary>
    public static Spot Landing(Station skin, int side, float height)
    {
        var edges = Enumerable.Range(0, skin.Count)
            .Where(at => Crosses(skin, at, height) && Mid(skin, at).X * side > 0);
        var edge = edges.MaxBy(at => Mid(skin, at).X * side);
        var (from, to) = (skin.Ring[edge], skin.Ring[(edge + 1) % skin.Count]);
        var point = Vector2.Lerp(from, to, Math.Clamp((height - from.Y) / (to.Y - from.Y), 0, 1));
        var run = to - from;
        // The ring runs counter-clockwise from the bow, so the outside is to the right of each edge.
        return new Spot(edge, point, Vector2.Normalize(new Vector2(run.Y, -run.X)));
    }

    // The edges that rise or fall through the height, which leaves out the flat ones.
    private static bool Crosses(Station skin, int at, float height)
    {
        var (from, to) = (skin.Ring[at], skin.Ring[(at + 1) % skin.Count]);
        return (from.Y - height) * (to.Y - height) <= 0 && Math.Abs(to.Y - from.Y) > 1e-4f;
    }

    private static Vector2 Mid(Station skin, int at) => (skin.Ring[at] + skin.Ring[(at + 1) % skin.Count]) / 2;
}

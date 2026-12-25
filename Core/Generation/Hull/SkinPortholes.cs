using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The row of round windows along each side of one deck of cabins: a disc of pale glass stood a little out of the skin
/// every so far, each bolted to the slab it stands on.
/// </summary>
internal static class SkinPortholes
{
    // A window's disc has this many sides, and stands this far out of the skin's face.
    private const int Sides = 10;
    private const float Proud = 0.03f;

    /// <summary>The id of the <paramref name="at"/>th window on the side <paramref name="side"/> points to.</summary>
    public static string Id(Room room, int side, int at) =>
        $"{SkinParts.Prefix}{room.Id}-porthole-{ShipSides.Name(side)}-{at.ToString(null, null)}";

    public static void Add(Skinning ctx, Room room, IReadOnlyList<Band> bands)
    {
        var porthole = ctx.Plan.Tunables.Outfit.Porthole;
        var span = porthole.SpanShare * (room.End - room.Start);
        var first = ((room.Start + room.End) / 2) - (span / 2);
        for (var at = 0; at < porthole.Count; at++)
        {
            var z = first + (porthole.Count == 1 ? span / 2 : span * at / (porthole.Count - 1));
            foreach (var side in ShipSides.Both)
            {
                Glaze(ctx, room, new Pane(side, at, SkinSide.Section(bands, z), z));
            }
        }
    }

    private static void Glaze(Skinning ctx, Room room, Pane pane)
    {
        var porthole = ctx.Plan.Tunables.Outfit.Porthole;
        var on = SkinSide.Landing(pane.Section.Skin, pane.Side, SkinSide.Middle(ctx, room) + porthole.Lift);
        var face = Vector3.Normalize(new Vector3(on.Normal, 0));
        var centre = new Vector3(on.Point, pane.Z) + (face * Proud);
        var up = Vector3.Cross(face, Vector3.UnitZ);
        var disc = new Disc(centre, up, porthole.Radius);
        var corners = Enumerable.Range(0, Sides).Select(at => Corner(disc, at)).ToList();
        var id = Id(room, pane.Side, pane.At);
        SkinSlabs.Add(ctx, new SkinSlab(id, corners, SkinParts.PortholeLook));
        ctx.Draft.BoltAt(id, pane.Section.Band.Slabs[on.Edge], new Vector3(on.Point, pane.Z));
    }

    // One corner of a disc in the plane of the ship's length and <up>, ordered so that its face looks outward.
    private static Vector3 Corner(Disc disc, int at)
    {
        var angle = 2 * MathF.PI * at / Sides;
        return disc.Middle + (disc.Radius * ((MathF.Cos(angle) * Vector3.UnitZ) + (MathF.Sin(angle) * disc.Up)));
    }

    private readonly record struct Disc(Vector3 Middle, Vector3 Up, float Radius);

    private readonly record struct Pane(int Side, int At, SkinSide.Cut Section, float Z);
}

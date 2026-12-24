using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Flares a nozzle out behind each engine of a run, from the plate that closes its stern, so every bell stands clear
/// of the skin. The bells' exits are sized from the stern, not from the small engine face inside it.
/// </summary>
internal static class EngineBells
{
    private const string EngineLook = "drive";

    // ASSUMPTION: a mouth fills this share of the room it has, from its middle line to the cap's side and to its
    // neighbour's, so that bells do not touch each other or run past the cap's edge.
    private const float Fit = 0.9f;

    public static void Add(Skinning ctx, SkinRun run, Station cap)
    {
        var engines = Engines(ctx, run).OrderBy(engine => engine.Center.X).ToList();
        if (engines.Count == 0)
        {
            return;
        }

        var bore = BoreOf(ctx, cap, [.. engines.Select(engine => engine.Center.X)]);
        foreach (var engine in engines)
        {
            Bell(ctx, new Mounting(run.Stern, cap, bore), engine);
        }
    }

    private static IEnumerable<PartDefinition> Engines(Skinning ctx, SkinRun run) =>
        ctx.Draft.Parts.Where(part => part.Look == EngineLook
            && run.Rooms.Any(room => part.Id.StartsWith($"{room.Id}-", StringComparison.Ordinal)));

    // The radius of every exit, which makes it round: as high as the cap allows and as wide as the bell beside it
    // leaves room. An exit stands behind the cap, so it may be wider than the cap, but its throat, which is smaller by
    // the flare, must still sit inside the cap's sides.
    private static Bore BoreOf(Skinning ctx, Station cap, IReadOnlyList<float> across)
    {
        var bell = ctx.Skin.Bell;
        var (left, right) = (cap.Ring.Min(corner => corner.X), cap.Ring.Max(corner => corner.X));
        var high = bell.Mouth * (cap.Ring.Max(corner => corner.Y) - cap.Ring.Min(corner => corner.Y)) / 2;
        var side = across.Min(x => Math.Min(x - left, right - x)) * Fit * bell.Flare;
        var gap = across.Zip(across.Skip(1), (from, to) => to - from).DefaultIfEmpty(float.MaxValue).Min();
        var radius = Math.Min(high, Math.Min(side, gap / 2 * Fit));
        return new Bore(radius, radius);
    }

    private static void Bell(Skinning ctx, Mounting mount, PartDefinition engine)
    {
        var id = $"{SkinParts.Prefix}bell-{engine.Id}";
        var rings = Nozzle.Of(ctx.Skin.Bell, Mouth(ctx.Skin.Bell.Sides, mount, engine.Center.X));
        var bands = SkinLoft.Add(ctx, new SkinLoft.Course(id, rings, Nozzle.Look));
        var throat = rings[0];
        foreach (var at in new[] { 0, throat.Count / 2 })
        {
            var corner = throat.Corner(at);
            ctx.Draft.BoltAt(Plate(mount, corner), bands[0].Slabs[at], corner);
        }

        var disc = Nozzle.Disc(ctx, $"{id}-disc", throat);
        var seat = throat.Corner(0) with { Z = throat.Z + (ctx.Skin.Thickness / 2) };
        ctx.Draft.BoltAt(Plate(mount, throat.Corner(0)), disc, seat);
    }

    private static string Plate(Mounting mount, Vector3 corner) =>
        SkinCap.SternPlateAt(mount.Ring, mount.Cap, new Vector2(corner.X, corner.Y));

    // The bore inscribed with the bell's sides, with a corner at the middle of each of its edges, on the stern's
    // last ring and in line with the engine behind it.
    private static Station Mouth(int sides, Mounting mount, float across)
    {
        var ring = mount.Ring;
        var middle = new Vector2(across, (ring.Ring.Max(corner => corner.Y) + ring.Ring.Min(corner => corner.Y)) / 2);
        var bore = mount.Bore;
        var points = Enumerable.Range(0, sides).Select(at => MathF.Tau * at / sides)
            .Select(angle => middle + new Vector2(bore.Wide * MathF.Cos(angle), bore.High * MathF.Sin(angle)));
        return new Station(ring.Z, middle, [.. points]);
    }

    private readonly record struct Bore(float Wide, float High);

    private readonly record struct Mounting(string Cap, Station Ring, Bore Bore);
}

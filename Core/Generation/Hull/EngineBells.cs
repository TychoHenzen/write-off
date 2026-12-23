using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Flares a bell out behind each engine of a run, from the plate that closes its stern, so every bell stands clear
/// of the skin. The bells' mouths are sized from the stern, not from the small engine face inside it.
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

    // The half width and half height of every mouth: as high as the cap allows, and as wide, so far as the cap's
    // sides and the bell beside it leave room.
    private static Bore BoreOf(Skinning ctx, Station cap, IReadOnlyList<float> across)
    {
        var (left, right) = (cap.Ring.Min(corner => corner.X), cap.Ring.Max(corner => corner.X));
        var high = ctx.Skin.BellMouth * (cap.Ring.Max(corner => corner.Y) - cap.Ring.Min(corner => corner.Y)) / 2;
        var side = across.Min(x => Math.Min(x - left, right - x)) * Fit;
        var gap = across.Zip(across.Skip(1), (from, to) => to - from).DefaultIfEmpty(float.MaxValue).Min();
        return new Bore(Math.Min(high, Math.Min(side, gap / 2 * Fit / ctx.Skin.BellFlare)), high);
    }

    private static void Bell(Skinning ctx, Mounting mount, PartDefinition engine)
    {
        var sides = ctx.Skin.BellSides;
        var mouth = Mouth(sides, mount, engine.Center.X);
        var flared = mouth.Scaled(ctx.Skin.BellFlare).At(mouth.Z + ctx.Skin.BellLength);
        var bands = SkinLoft.Add(ctx, $"{SkinParts.Prefix}bell-{engine.Id}", [mouth, flared]);
        foreach (var at in new[] { 0, sides / 2 })
        {
            var corner = mouth.Corner(at);
            var plate = SkinCap.SternPlateAt(mount.Ring, mount.Cap, new Vector2(corner.X, corner.Y));
            ctx.Draft.BoltAt(plate, bands[0].Slabs[at], corner);
        }
    }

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

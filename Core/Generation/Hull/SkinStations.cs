namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The rings of a run's skin, front to back: the nose, then the section of the first module at its bow, at each joint
/// a ring that holds both modules it joins with a ring of each module on either side of it, and the section of the
/// last module at its stern. A module keeps its own section between its joints, and the skin rises to a joint and
/// falls from it, so it never cuts into a module.
/// </summary>
internal static class SkinStations
{
    public static IReadOnlyList<Station> Of(Skinning ctx, SkinRun run) =>
        SkinSplit.Of(ctx, [.. Nose(ctx, run), .. Body(ctx, run)]);

    private static IEnumerable<Station> Nose(Skinning ctx, SkinRun run)
    {
        var bow = ctx.Ring(run.Rooms[0], run.Rooms[0].Start - ctx.Plan.Thickness);
        var reach = ctx.Skin.NoseShare * run.Length;
        // ASSUMPTION: a pod gets a plain cone for a nose, because each ring adds a band of slabs and the ship has
        // parts to spare only for the nose of its spine.
        var rings = run.Rooms[0].OnSpine ? ctx.Skin.Nose : [ctx.Skin.Nose.MaxBy(ring => ring.Along)!];
        return rings.OrderByDescending(ring => ring.Along)
            .Select(ring => bow.Scaled(ring.Scale).At(bow.Z - (ring.Along * reach)));
    }

    private static IEnumerable<Station> Body(Skinning ctx, SkinRun run)
    {
        var (first, last) = (run.Rooms[0], run.Rooms[^1]);
        var joints = Enumerable.Range(1, run.Rooms.Count - 1)
            .SelectMany(at => Joint(ctx, run.Rooms[at - 1], run.Rooms[at]));
        // ASSUMPTION: the end walls of a run stand up to a plate thick outside the stretch of ship their module
        // takes, so the skin starts and ends that far beyond it.
        var margin = ctx.Plan.Thickness;
        return [ctx.Ring(first, first.Start - margin), .. joints, ctx.Ring(last, last.End + margin)];
    }

    // Each module keeps its own section to near its ends, then the skin rises to the joint's ring, which holds both
    // modules and is raised by the maker's joint scale, the collar of a tube hull, stays there for the joint's flat,
    // and falls to the next module.
    private static IEnumerable<Station> Joint(Skinning ctx, Room fore, Room aft)
    {
        var (flat, rise) = (ctx.Skin.JointFlat, ctx.Skin.JointReach);
        var span = Math.Min(fore.End - fore.Start, aft.End - aft.Start) / 3;
        var reach = Math.Min(flat + rise, span);
        var around = Cross.Of(fore, ctx.Plan).Max(Cross.Of(aft, ctx.Plan));
        var ridge = ctx.Profile.Section(around, aft.Start).Scaled(ctx.Skin.JointScale);
        yield return ctx.Ring(fore, aft.Start - reach);
        yield return ridge.At(aft.Start - flat);
        if (flat > 0)
        {
            yield return ridge.At(aft.Start + flat);
        }

        yield return ctx.Ring(aft, aft.Start + reach);
    }
}

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The rings of a run's skin, front to back: the nose, then one envelope over every module with a ring wherever its
/// size starts to change at a new rate and at each bead of a collar, and last the stern, which tapers to a ring that
/// the cap closes. The skin slopes between the modules' sizes over the narrower module and never steps.
/// </summary>
internal static class SkinStations
{
    // Rings closer along the ship than this are one ring.
    private const float Sliver = 0.01f;

    public static IReadOnlyList<Station> Of(Skinning ctx, SkinRun run)
    {
        var envelope = SkinEnvelope.Of(ctx, run);
        var body = Body(ctx, run, envelope);
        return SkinSplit.Of(ctx, [.. Nose(ctx, run, envelope), .. body, Stern(ctx, body[^1])]);
    }

    private static IEnumerable<Station> Nose(Skinning ctx, SkinRun run, SkinEnvelope envelope)
    {
        var z = run.Rooms[0].Start - ctx.Plan.Thickness;
        var bow = ctx.Profile.Section(envelope.At(z), z);
        var reach = ctx.Skin.NoseShare * run.Length;
        // ASSUMPTION: a pod gets a plain cone for a nose, because each ring adds a band of slabs and the ship has
        // parts to spare only for the nose of its spine.
        var rings = run.Rooms[0].OnSpine ? ctx.Skin.Nose : [ctx.Skin.Nose.MaxBy(ring => ring.Along)!];
        return rings.OrderByDescending(ring => ring.Along)
            .Select(ring => bow.Scaled(ring.Scale).At(bow.Z - (ring.Along * reach)));
    }

    private static List<Station> Body(Skinning ctx, SkinRun run, SkinEnvelope envelope)
    {
        var (first, last) = (run.Rooms[0].Start - ctx.Plan.Thickness, run.Rooms[^1].End + ctx.Plan.Thickness);
        var inside = envelope.Breaks().Concat(SkinCollars.Breaks(ctx, run))
            .Where(z => z > first + Sliver && z < last - Sliver)
            .Order();
        var places = new List<float> { first };
        foreach (var z in inside.Where(z => z - places[^1] > Sliver))
        {
            places.Add(z);
        }

        places.Add(last);
        return [.. places.Select(z => ctx.Profile.Section(envelope.At(z), z).Scaled(SkinCollars.Scale(ctx, run, z)))];
    }

    // The skin does not stop at the stern but closes in over a stretch long enough to keep it as shallow a slope
    // as the rest of the hull, so the drive machinery stands inside it and the bells flare from its end.
    private static Station Stern(Skinning ctx, Station last)
    {
        var scale = ctx.Skin.SternScale;
        return last.Scaled(scale).At(last.Z + (ctx.Skin.SlopeRun * (1 - scale) * last.Reach));
    }
}

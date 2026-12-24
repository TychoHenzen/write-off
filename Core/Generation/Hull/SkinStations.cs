namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The rings of a run's skin, front to back: the nose, then one envelope over every module with a ring wherever its
/// size starts to change at a new rate and at each bead of a collar, and last the stern, which tapers to a ring that
/// the cap closes. The skin slopes between the modules' sizes over the narrower module and never steps. A maker with a
/// bow tapers the whole bridge module and the nose as one.
/// </summary>
internal static class SkinStations
{
    // Rings closer along the ship than this are one ring.
    private const float Sliver = 0.01f;

    public static IReadOnlyList<Station> Of(Skinning ctx, SkinRun run)
    {
        var frame = new Frame(ctx, run, SkinEnvelope.Of(ctx, run), SkinBow.Of(ctx, run));
        var body = Body(frame);
        return SkinSplit.Of(ctx, [.. Nose(frame), .. body, Stern(ctx, body[^1])]);
    }

    private static IEnumerable<Station> Nose(Frame frame)
    {
        var (ctx, run) = (frame.Ctx, frame.Run);
        var z = run.Rooms[0].Start - ctx.Plan.Thickness;
        if (frame.Bow is not null)
        {
            return [frame.Bow.Section(ctx, frame.Envelope.At(z), frame.Bow.Tip)];
        }

        var bare = ctx.Profile.Section(frame.Envelope.At(z), z);
        var reach = ctx.Skin.NoseShare * run.Length;
        // ASSUMPTION: a pod gets a plain cone for a nose, because each ring adds a band of slabs and the ship has
        // parts to spare only for the nose of its spine.
        var rings = run.Rooms[0].OnSpine ? ctx.Skin.Nose : [ctx.Skin.Nose.MaxBy(ring => ring.Along)!];
        return rings.OrderByDescending(ring => ring.Along)
            .Select(ring => bare.Scaled(ring.Scale).At(bare.Z - (ring.Along * reach)));
    }

    private static List<Station> Body(Frame frame)
    {
        var (ctx, run) = (frame.Ctx, frame.Run);
        var (first, last) = (run.Rooms[0].Start - ctx.Plan.Thickness, run.Rooms[^1].End + ctx.Plan.Thickness);
        var taper = frame.Bow is null ? [] : new[] { frame.Bow.Aft };
        var inside = frame.Envelope.Breaks().Concat(SkinCollars.Breaks(ctx, run)).Concat(taper)
            .Where(z => z > first + Sliver && z < last - Sliver)
            .Order();
        var places = new List<float> { first };
        foreach (var z in inside.Where(z => z - places[^1] > Sliver))
        {
            places.Add(z);
        }

        places.Add(last);
        return [.. places.Select(z => Ring(frame, z).Scaled(SkinCollars.Scale(ctx, run, z)))];
    }

    private static Station Ring(Frame frame, float z) =>
        frame.Bow?.Section(frame.Ctx, frame.Envelope.At(z), z) ?? frame.Ctx.Profile.Section(frame.Envelope.At(z), z);

    private sealed record Frame(Skinning Ctx, SkinRun Run, SkinEnvelope Envelope, SkinBow? Bow);

    // The skin does not stop at the stern but closes in over a stretch long enough to keep it as shallow a slope
    // as the rest of the hull, so the drive machinery stands inside it and the bells flare from its end.
    private static Station Stern(Skinning ctx, Station last)
    {
        var scale = ctx.Skin.SternScale;
        return last.Scaled(scale).At(last.Z + (ctx.Skin.SlopeRun * (1 - scale) * last.Reach));
    }
}

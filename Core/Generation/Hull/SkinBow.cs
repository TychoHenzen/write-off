namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The raked bow of a spine's skin: one taper that starts at the bridge's aft wall and runs forward over the whole
/// bridge module to a blunt tip. The width narrows steadily, the roof stays nearly level and the floor rises, but never
/// past the bridge's own plating, so that the bridge room and its fittings stay inside the skin.
/// </summary>
internal sealed class SkinBow
{
    private readonly BowTunables _bow;
    private readonly float _width;
    private readonly Cross _bridge;
    private readonly float _front;

    private SkinBow(Skinning ctx, SkinRun run)
    {
        var bridge = run.Rooms[0];
        (_bow, _width) = (ctx.Skin.Bow!, ctx.Skin.Nose[0].Scale);
        (_bridge, _front) = (Cross.Of(bridge, ctx.Plan), bridge.Start - ctx.Plan.Thickness);
        (Aft, Tip) = (bridge.End, _front - (ctx.Skin.NoseShare * run.Length));
    }

    /// <summary>Where the taper starts: the aft wall of the bridge module.</summary>
    public float Aft { get; }

    /// <summary>Where the bow's tip lies.</summary>
    public float Tip { get; }

    /// <summary>The bow of a run's skin, or null where the maker gives none or the run is a pod's.</summary>
    public static SkinBow? Of(Skinning ctx, SkinRun run) =>
        ctx.Skin.Bow is null || !run.Rooms[0].OnSpine ? null : new SkinBow(ctx, run);

    /// <summary>The ring of the skin at <paramref name="z"/>, round the envelope's <paramref name="face"/>.</summary>
    public Station Section(Skinning ctx, Cross face, float z)
    {
        var narrowed = Narrow(ctx, face, Math.Clamp((Aft - z) / (Aft - Tip), 0, 1));
        var held = z >= _front && z <= Aft ? narrowed.Holding(_bridge) : narrowed;
        return ctx.Profile.Section(held, z);
    }

    // The face after a share of the taper, so that the ring round it is narrower and lower by that share of the way to
    // the tip's size. Most of the height comes off the floor, and little off the roof.
    private Cross Narrow(Skinning ctx, Cross face, float progress)
    {
        var ring = ctx.Profile.Section(face, 0);
        var lost = ring.Height * (1 - Lerp(1, _bow.Height, progress));
        return face with
        {
            Half = face.Half - (ring.Width * (1 - Lerp(1, _width, progress)) / 2),
            Top = face.Top - (lost * _bow.Roof),
            Bottom = face.Bottom + (lost * (1 - _bow.Roof)),
        };
    }

    private static float Lerp(float from, float to, float share) => from + ((to - from) * share);
}

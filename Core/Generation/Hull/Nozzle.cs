namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The shape of an engine bell: a narrow throat at the stern's plate that flares in a curve to a round exit, and a dark
/// disc in the throat so the plate's skin does not show through the mouth.
/// </summary>
internal static class Nozzle
{
    /// <summary>The look of every slab of a bell, which the ship's art paints as dark heat-tinted metal.</summary>
    public const string Look = SkinParts.BellLook;

    // ASSUMPTION: four rings, so three bands, make a curve that reads as a flare while a ship with several engines
    // still stays under the cap on the bodies the physics keeps awake.
    private const int Rings = 4;

    // ASSUMPTION: the disc stands this share of the throat's size, so its edge clears the first ring's slabs.
    private const float Plug = 0.92f;

    /// <summary>The rings from the throat to <paramref name="exit"/>, which lies aft of the throat.</summary>
    public static IReadOnlyList<Station> Of(BellTunables bell, Station exit)
    {
        var length = Math.Max(bell.Length, bell.LengthRatio * Diameter(exit));
        var throat = 1 / bell.Flare;
        return [.. Enumerable.Range(0, Rings).Select(at => (float)at / (Rings - 1)).Select(share =>
            exit.Scaled(throat + ((1 - throat) * Opened(share, bell.Curve))).At(exit.Z + (length * share)))];
    }

    /// <summary>The disc in the throat: one slab facing aft, set just behind the plate.</summary>
    public static string Disc(Skinning ctx, string id, Station throat)
    {
        var rim = throat.Scaled(Plug).At(throat.Z + ctx.Skin.Thickness);
        SkinSlabs.Add(ctx, new SkinSlab(id, [.. Enumerable.Range(0, rim.Count).Select(rim.Corner)], Look));
        return id;
    }

    // How much of the way from the throat's size to the exit's the bell has opened by this share of its length.
    private static float Opened(float share, float curve) => 1 - MathF.Pow(1 - share, curve);

    private static float Diameter(Station ring) => Math.Max(
        ring.Ring.Max(corner => corner.X) - ring.Ring.Min(corner => corner.X),
        ring.Ring.Max(corner => corner.Y) - ring.Ring.Min(corner => corner.Y));
}

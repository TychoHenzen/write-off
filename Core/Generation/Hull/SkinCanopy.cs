namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The cockpit over a spine's bridge: a low angular block on the roof with a sloped front and a band of dark windows
/// across its front and sides. Its slabs are welded to each other and to the roof they stand on, so the hull stays one
/// closed skin that the cutter goes through slab by slab, as it does everywhere else.
/// </summary>
internal static class SkinCanopy
{
    // ASSUMPTION: the block's slabs reach this far below the lowest roof under them, so that no gap shows between
    // the roof and the block where the roof slopes.
    private const float Sunk = 0.5f;

    public static void Add(Skinning ctx, SkinRun run, IReadOnlyList<Band> bands)
    {
        if (ctx.Skin.Canopy is not { } tune || !run.Rooms[0].OnSpine)
        {
            return;
        }

        var roof = new SkinRoof(bands);
        var box = Block(tune, run.Rooms[0], roof);
        var prefix = $"{run.Prefix}-canopy";
        var slabs = box.Slabs(prefix).ToList();
        foreach (var slab in slabs)
        {
            SkinSlabs.Add(ctx, slab.Id, slab.Corners, slab.Look);
        }

        Fuse(ctx, slabs);
        CanopySeat.Weld(ctx, new CanopySeat.Place(prefix, box, roof));
    }

    // The block over the middle of the bridge module, as wide as its share of the skin's width where it ends.
    private static CanopyBox Block(CanopyTunables tune, Room bridge, SkinRoof roof)
    {
        var length = tune.Length * (bridge.End - bridge.Start);
        var middle = (bridge.Start + bridge.End) / 2;
        var (front, back) = (middle - (length / 2), middle + (length / 2));
        var heights = Enumerable.Range(0, 5).Select(at => roof.At(front + ((back - front) * at / 4))).ToList();
        var ring = roof.Ring(back);
        var (left, right) = (ring.Ring.Min(corner => corner.X), ring.Ring.Max(corner => corner.X));
        var half = tune.Width * (right - left) / 2;
        var (across, highest) = ((left + right) / 2, heights.Max());
        // ASSUMPTION: the sloped front takes at most half the block's length, so that a roof is left on top of it.
        return new CanopyBox(
            across - half, across + half, front, back, heights.Min() - Sunk, highest + (tune.Window * tune.Height),
            highest + tune.Height, Math.Min(tune.Rake, length / 2));
    }

    // Each pair of slabs that share an edge is welded along it.
    private static void Fuse(Skinning ctx, IReadOnlyList<CanopyBox.CanopySlab> slabs)
    {
        for (var at = 0; at < slabs.Count; at++)
        {
            foreach (var second in slabs.Skip(at + 1))
            {
                var shared = slabs[at].Corners.Intersect(second.Corners).ToList();
                if (shared.Count == 2)
                {
                    SkinBolts.Weld(ctx, new SkinBolts.Seam(slabs[at].Id, second.Id, shared[0], shared[1]));
                }
            }
        }
    }
}

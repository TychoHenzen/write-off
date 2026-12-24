namespace WriteOff.Core.Generation.Hull;

/// <summary>Skins the stretch between rings: a slab for each edge of the outline, all welded together.</summary>
internal static class SkinLoft
{
    /// <summary>The bands from one ring to the next, with every slab welded to its neighbours.</summary>
    public static IReadOnlyList<Band> Add(Skinning ctx, Course course)
    {
        var (prefix, rings, look) = (course.Prefix, course.Rings, course.Look);
        var bands = Enumerable.Range(0, rings.Count - 1)
            .Select(at => Cut(ctx, new Stretch($"{prefix}-{at}", rings[at], rings[at + 1]), look))
            .ToList();
        foreach (var band in bands)
        {
            RoundAbout(ctx, band);
        }

        for (var at = 0; at + 1 < bands.Count; at++)
        {
            Along(ctx, bands[at], bands[at + 1]);
        }

        return bands;
    }

    // The corners of each slab run from the ring behind to the ring ahead, so that its outside faces away from the
    // middle line. The rings have the same edge directions, so the four corners lie in one plane.
    private static Band Cut(Skinning ctx, Stretch stretch, string look)
    {
        var (id, from, to) = (stretch.Id, stretch.From, stretch.To);
        var slabs = Enumerable.Range(0, from.Count).Select(at => $"{id}-{at}").ToList();
        for (var at = 0; at < slabs.Count; at++)
        {
            var corners = new[] { from.Corner(at), from.Corner(at + 1), to.Corner(at + 1), to.Corner(at) };
            SkinSlabs.Add(ctx, new SkinSlab(slabs[at], corners, look));
        }

        return new Band(from, to, slabs);
    }

    /// <summary>The rings to loft through, from the bow to the stern, the id the slabs start with and their look.</summary>
    public readonly record struct Course(string Prefix, IReadOnlyList<Station> Rings, string Look = "");

    private readonly record struct Stretch(string Id, Station From, Station To);

    // Each slab is welded to the one beside it along the edge that runs from one ring to the next.
    private static void RoundAbout(Skinning ctx, Band band)
    {
        for (var at = 0; at < band.Slabs.Count; at++)
        {
            var next = (at + 1) % band.Slabs.Count;
            var (first, second) = (band.Slabs[at], band.Slabs[next]);
            SkinBolts.Weld(ctx, new SkinBolts.Seam(first, second, band.From.Corner(next), band.To.Corner(next)));
        }
    }

    // Each slab is welded to the one ahead of it along the ring they share.
    private static void Along(Skinning ctx, Band behind, Band ahead)
    {
        for (var at = 0; at < behind.Slabs.Count; at++)
        {
            var (first, second) = (behind.Slabs[at], ahead.Slabs[at]);
            SkinBolts.Weld(ctx, new SkinBolts.Seam(first, second, behind.To.Corner(at), behind.To.Corner(at + 1)));
        }
    }
}

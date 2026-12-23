namespace WriteOff.Core.Generation.Hull;

/// <summary>Closes the tip of a nose with one flat plate.</summary>
internal static class SkinCap
{
    public static void Add(Skinning ctx, string id, Band first)
    {
        var tip = first.From;
        SkinSlabs.Add(ctx, id, [.. Enumerable.Range(0, tip.Count).Reverse().Select(tip.Corner)]);
        for (var at = 0; at < tip.Count; at++)
        {
            var edge = new SkinBolts.Edge(tip.Corner(at), tip.Corner(at + 1));
            SkinBolts.Weld(ctx, id, first.Slabs[at], edge);
        }
    }
}

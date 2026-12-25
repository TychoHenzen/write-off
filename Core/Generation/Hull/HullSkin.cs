namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Wraps the ship in one skin: slabs over every module that run from a nose at the bow to a closed stern, sloping
/// where a narrow module meets a wider one, shaped in the maker's style, with a bell behind each engine and, where its
/// maker gives one, a canopy over the bridge, and the tanks and portholes that show a role from outside.
/// The skin lies outside the plating, so the player cuts through it to reach the rooms.
/// </summary>
internal static class HullSkin
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var ctx = Skinning.For(draft, plan);
        foreach (var run in SkinRun.Of(plan))
        {
            var bands = SkinLoft.Add(ctx, new SkinLoft.Course(run.Prefix, SkinStations.Of(ctx, run)));
            SkinCap.Nose(ctx, $"{run.Prefix}-cap", bands[0]);
            SkinCap.Stern(ctx, run.Stern, bands[^1]);
            SkinAnchors.Add(ctx, run, bands);
            SkinCanopy.Add(ctx, run, bands);
            SkinOutfit.Add(ctx, run, bands);
            EngineBells.Add(ctx, run, bands[^1].To);
        }
    }
}

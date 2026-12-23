namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The collar that a tube hull wears at each joint between two modules: a thin bead on the continuous tube, which
/// swells the section by the maker's joint scale for the joint's flat and falls back to the tube over its reach.
/// A maker whose joint scale is 1 wears none.
/// </summary>
internal static class SkinCollars
{
    /// <summary>The places along the ship where a bead starts to rise, levels out, or has fallen back.</summary>
    public static IEnumerable<float> Breaks(Skinning ctx, SkinRun run)
    {
        var (flat, edge) = (ctx.Skin.JointFlat, ctx.Skin.JointFlat + ctx.Skin.JointReach);
        return Joints(ctx, run).SelectMany(joint => new[] { joint - edge, joint - flat, joint + flat, joint + edge });
    }

    /// <summary>How much the section swells at <paramref name="z"/>, from 1 for a bare tube.</summary>
    public static float Scale(Skinning ctx, SkinRun run, float z)
    {
        var (flat, reach) = (ctx.Skin.JointFlat, ctx.Skin.JointReach);
        var near = Joints(ctx, run).Select(joint => Math.Abs(z - joint)).DefaultIfEmpty(float.MaxValue).Min();
        var share = Math.Clamp(1 - ((near - flat) / reach), 0, 1);
        return 1 + ((ctx.Skin.JointScale - 1) * share);
    }

    private static IEnumerable<float> Joints(Skinning ctx, SkinRun run) =>
        ctx.Skin.JointScale > 1 ? run.Rooms.Skip(1).Select(room => room.Start) : [];
}

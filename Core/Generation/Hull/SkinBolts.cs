using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Joins two plates of the skin along the edge they share.</summary>
internal static class SkinBolts
{
    /// <summary>One weld near each end of the edge, or one in its middle when it is short.</summary>
    public static void Weld(Skinning ctx, Seam seam)
    {
        var inset = ctx.Plan.Tunables.BoltInset;
        var (from, to) = (seam.From, seam.To);
        var length = Vector3.Distance(from, to);
        var along = (to - from) / length;
        IReadOnlyList<Vector3> places = length > 3 * inset
            ? [from + (along * inset), to - (along * inset)]
            : [(from + to) / 2];
        foreach (var place in places)
        {
            ctx.Draft.WeldAt(seam.First, seam.Second, place);
        }
    }

    /// <summary>The edge of the skin, between two of its corners, where two plates meet.</summary>
    public readonly record struct Seam(string First, string Second, Vector3 From, Vector3 To);
}

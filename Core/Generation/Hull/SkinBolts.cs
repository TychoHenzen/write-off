using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Joins two plates of the skin along the edge they share.</summary>
internal static class SkinBolts
{
    /// <summary>One weld near each end of the edge, or one in its middle when it is short.</summary>
    public static void Weld(Skinning ctx, string first, string second, Edge edge)
    {
        var inset = ctx.Plan.Tunables.BoltInset;
        var length = Vector3.Distance(edge.From, edge.To);
        var along = (edge.To - edge.From) / length;
        IReadOnlyList<Vector3> places = length > 3 * inset
            ? [edge.From + (along * inset), edge.To - (along * inset)]
            : [(edge.From + edge.To) / 2];
        foreach (var place in places)
        {
            ctx.Draft.JoinAt(JointKind.Weld, first, second, place);
        }
    }

    /// <summary>An edge of the skin, between two of its corners.</summary>
    public readonly record struct Edge(Vector3 From, Vector3 To);
}

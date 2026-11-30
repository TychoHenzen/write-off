using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>What the grapple's ray is on, the piece that holds it, and whether the grapple can take it.</summary>
public sealed record GrappleSight(GrappleTarget Target, Piece Piece, HookVerdict Verdict)
{
    /// <summary>
    /// The sight of <paramref name="target"/>. A piece joined to the keel is held by the jaws; a free piece over the
    /// grapple's <see cref="GrappleTunables.MaxMass"/> is too heavy.
    /// </summary>
    public static GrappleSight Of(StructureGraph graph, GrappleTarget target, GrappleTunables tunables)
    {
        var piece = graph.PieceOf(target.Part);
        var verdict = piece.Parts.Any(part => part.Id == graph.Keel) ? HookVerdict.HeldByJaws
            : piece.Mass > tunables.MaxMass ? HookVerdict.TooHeavy
            : HookVerdict.Hookable;
        return new GrappleSight(target, piece, verdict);
    }
}

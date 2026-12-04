using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>What the grapple's ray is on, the piece that holds it, and whether the grapple can take it.</summary>
public sealed record GrappleSight(GrappleTarget Target, Piece Piece, HookVerdict Verdict)
{
    /// <summary>
    /// The sight of <paramref name="target"/>. A piece joined to the keel is held by the beams; a free piece over the
    /// grapple's <see cref="GrappleTunables.MaxMass"/>, not counting its lance slag, is too heavy.
    /// </summary>
    public static GrappleSight Of(StructureGraph graph, GrappleTarget target, GrappleTunables tunables)
    {
        var piece = graph.PieceOf(target.Part);
        // ASSUMPTION: lance slag does not count against the cap, because a roof plate weighs exactly the cap and every
        // part but the keel is meant to move once cut free, with the lance too.
        var rated = piece.Parts.Sum(part => part.Mass - part.Slag);
        var verdict = piece.Parts.Any(part => part.Id == graph.Keel) ? HookVerdict.HeldByBeams
            : rated > tunables.MaxMass ? HookVerdict.TooHeavy
            : HookVerdict.Hookable;
        return new GrappleSight(target, piece, verdict);
    }
}

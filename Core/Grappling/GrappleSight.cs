using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>What the grapple's ray is on, the piece that holds it, and whether the grapple can take it.</summary>
public sealed record GrappleSight(GrappleTarget Target, Piece Piece, HookVerdict Verdict)
{
    /// <summary>
    /// The sight of <paramref name="target"/>. A piece joined to the keel is held by the beams, unless the ray is on a
    /// component, which the grapple can tear loose. A piece over the grapple's <see cref="GrappleTunables.MaxMass"/>,
    /// not counting its lance slag, is too heavy: for a component to tear loose, the component alone.
    /// </summary>
    public static GrappleSight Of(StructureGraph graph, GrappleTarget target, GrappleTunables tunables)
    {
        var piece = graph.PieceOf(target.Part);
        var joined = piece.Parts.Any(part => part.Id == graph.Keel);
        var verdict = joined ? Joined(graph, graph.Part(target.Part), tunables) : Free(piece.Parts, tunables);
        return new GrappleSight(target, piece, verdict);
    }

    // ASSUMPTION: a component to tear loose weighs as itself, because tearing its joints out frees it from the ship.
    private static HookVerdict Joined(StructureGraph graph, Part aimed, GrappleTunables tunables)
    {
        if (aimed.Kind != PartKind.Component || aimed.Id == graph.Keel)
        {
            return HookVerdict.HeldByBeams;
        }

        return Free([aimed], tunables) == HookVerdict.Hookable ? HookVerdict.Tearable : HookVerdict.TooHeavy;
    }

    // ASSUMPTION: lance slag does not count against the cap, because a roof plate weighs exactly the cap and every part
    // but the keel is meant to move once cut free, with the lance too.
    private static HookVerdict Free(IEnumerable<Part> parts, GrappleTunables tunables) =>
        parts.Sum(part => part.Mass - part.Slag) > tunables.MaxMass ? HookVerdict.TooHeavy : HookVerdict.Hookable;
}

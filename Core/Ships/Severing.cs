namespace WriteOff.Core.Ships;

/// <summary>Cuts joints out of a ship. The graph never changes in place; each cut returns the ship after it.</summary>
public static class Severing
{
    /// <summary>
    /// Removes the joint and adds the slag the cut leaves, half on each of the two parts it held. When that was the
    /// last joint between them, the piece splits: the half holding the keel stays in the jaws; otherwise the heavier
    /// half keeps the body, and of two equal halves the one with the first part id does.
    /// </summary>
    /// <param name="graph">The ship before the cut.</param>
    /// <param name="joint">The joint to cut.</param>
    /// <param name="slag">The slag the cut leaves, in kg, 0 for a clean cut.</param>
    /// <exception cref="KeyNotFoundException">The ship has no such joint.</exception>
    public static Severance Sever(StructureGraph graph, JointId joint, double slag)
    {
        var cut = graph.Joint(joint);
        var parts = graph.Parts.Select(part => Slagged(part, cut, slag / 2));
        var after = new StructureGraph(graph.Keel, parts, graph.Joints.Where(other => other.Id != joint));
        return new Severance(after, cut, Split(after, cut));
    }

    private static Part Slagged(Part part, Joint cut, double slag)
    {
        var held = part.Id == cut.A || part.Id == cut.B;
        return held ? part with { Slag = part.Slag + slag } : part;
    }

    private static PieceSplit? Split(StructureGraph graph, Joint cut)
    {
        var a = graph.PieceOf(cut.A);
        var b = graph.PieceOf(cut.B);
        if (a.Parts.Any(part => part.Id == cut.B))
        {
            return null;
        }

        return Keeps(graph.Keel, a, b) ? new PieceSplit(Ids(a), Ids(b)) : new PieceSplit(Ids(b), Ids(a));
    }

    private static bool Keeps(PartId keel, Piece a, Piece b)
    {
        if (a.Parts.Concat(b.Parts).Any(part => part.Id == keel))
        {
            return a.Parts.Any(part => part.Id == keel);
        }

        var firstId = string.CompareOrdinal(a.Parts[0].Id.Value, b.Parts[0].Id.Value) < 0;
        return a.Mass != b.Mass ? a.Mass > b.Mass : firstId;
    }

    private static List<PartId> Ids(Piece piece) => piece.Parts.Select(part => part.Id).ToList();
}

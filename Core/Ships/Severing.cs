namespace WriteOff.Core.Ships;

/// <summary>Cuts joints out of a ship. The graph never changes in place; each cut returns the ship after it.</summary>
public static class Severing
{
    /// <summary>
    /// Removes the joint and adds the slag the cut leaves, half on each of the two parts it held. When that was the
    /// last joint between them, the piece splits as <see cref="PieceSplit.Between"/> says.
    /// </summary>
    /// <param name="graph">The ship before the cut.</param>
    /// <param name="joint">The joint to cut.</param>
    /// <param name="slag">The slag the cut leaves, in kg, 0 for a clean cut.</param>
    /// <exception cref="KeyNotFoundException">The ship has no such joint.</exception>
    public static Severance Sever(StructureGraph graph, JointId joint, double slag)
    {
        var cut = graph.Joint(joint);
        var parts = graph.Parts.Select(part => Slagged(part, cut, slag / 2));
        var joints = graph.Joints.Where(other => other.Id != joint);
        return new Severance(new StructureGraph(graph.Keel, parts, joints), cut);
    }

    private static Part Slagged(Part part, Joint cut, double slag)
    {
        var held = part.Id == cut.A || part.Id == cut.B;
        return held ? part with { Slag = part.Slag + slag } : part;
    }
}

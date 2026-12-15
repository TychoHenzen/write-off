using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>Cuts joints out of a ship. The graph never changes in place; each cut returns the ship after it.</summary>
public static class Severing
{
    /// <summary>
    /// Removes the joint and adds the slag the cut leaves, half on each of the two parts it held. When that was the
    /// last joint between them, the piece splits as <see cref="PieceSplit.Between"/> says. A space that either part
    /// borders and that still holds its air blows out, and holds none after the cut. Either part still holding fuel
    /// ignites, and the fire burns up all the fuel it held.
    /// </summary>
    /// <param name="graph">The ship before the cut.</param>
    /// <param name="joint">The joint to cut.</param>
    /// <param name="slag">The slag the cut leaves, in kg, 0 for a clean cut.</param>
    /// <exception cref="KeyNotFoundException">The ship has no such joint.</exception>
    public static Severance Sever(StructureGraph graph, JointId joint, double slag)
    {
        var cut = graph.Joint(joint);
        var live = LiveCut.Of(graph, cut);
        var parts = graph.Parts.Select(part => cut.Holds(part.Id) ? Scarred(part, slag / 2) : part)
            .Select(part => Emptied(part, live.Spaces));
        var joints = graph.Joints.Where(other => other.Id != joint);
        var after = new StructureGraph(graph.Keel, parts, joints);
        return new Severance(after, cut)
        {
            Burned = [.. live.Fuelled.Select(part => part.Id)],
            BlownSpaces = live.Spaces,
        };
    }

    // A part that borders none of the spaces that blew out stays as it was.
    private static Part Emptied(Part part, IReadOnlyList<Box> blown) =>
        part.Pressurised.Any(space => blown.Contains(space))
            ? part with { Pressurised = [.. part.Pressurised.Where(space => !blown.Contains(space))] }
            : part;

    // A part the joint held, after the cut. The fire burns fuel only, so the part's other fluids stay in it.
    private static Part Scarred(Part part, double slag) => LiveCut.Burnt(part) with { Slag = part.Slag + slag };
}

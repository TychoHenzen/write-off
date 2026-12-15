using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>Cuts joints out of a ship. The graph never changes in place; each cut returns the ship after it.</summary>
public static class Severing
{
    // ASSUMPTION: only the fluid "fuel" ignites; the other fluids in Data/sorting.json do not.
    private static readonly Fluid Fuel = new("fuel");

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
        Part[] held = [graph.Part(cut.A), graph.Part(cut.B)];
        var blown = held.SelectMany(part => part.Pressurised).ToHashSet();
        var parts = graph.Parts.Select(part => Emptied(Burned(Slagged(part, cut, slag / 2), cut), blown));
        var joints = graph.Joints.Where(other => other.Id != joint);
        var after = new StructureGraph(graph.Keel, parts, joints);
        return new Severance(after, cut) { Ignited = held.Any(HoldsFuel), BlownSpaces = [.. blown] };
    }

    private static bool HoldsFuel(Part part) => part.Fluids.Any(fluid => fluid.Fluid == Fuel);

    // A part that borders none of the spaces that blew out stays as it was.
    private static Part Emptied(Part part, IReadOnlySet<Box> blown) =>
        part.Pressurised.Any(blown.Contains)
            ? part with { Pressurised = [.. part.Pressurised.Where(space => !blown.Contains(space))] }
            : part;

    // The fire burns fuel only, in the parts the joint held, so a part's other fluids stay in it.
    private static Part Burned(Part part, Joint cut) =>
        part.Id == cut.A || part.Id == cut.B
            ? part with { Fluids = [.. part.Fluids.Where(fluid => fluid.Fluid != Fuel)] }
            : part;

    private static Part Slagged(Part part, Joint cut, double slag)
    {
        var held = part.Id == cut.A || part.Id == cut.B;
        return held ? part with { Slag = part.Slag + slag } : part;
    }
}

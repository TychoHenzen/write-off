namespace WriteOff.Core.Ships;

/// <summary>Tears parts loose from a ship. Like <see cref="Severing"/>, each tear returns the ship after it.</summary>
public static class Tearing
{
    /// <summary>
    /// Tears out the first joint that holds <paramref name="part"/>, in id order, and costs the part
    /// <paramref name="damage"/> of its condition, as a share of full condition and never more than it has left. The
    /// part keeps the damage, because it lowers what its materials pay as scrap. A torn joint leaves no slag.
    /// </summary>
    /// <exception cref="ArgumentException">No joint holds the part.</exception>
    /// <exception cref="KeyNotFoundException">The ship has no such part.</exception>
    public static Severance Tear(StructureGraph graph, PartId part, double damage)
    {
        var joints = graph.JointsOf(part);
        if (joints.Count == 0)
        {
            throw new ArgumentException($"No joint holds {part}, so there is nothing to tear.", nameof(part));
        }

        var whole = graph.Part(part);
        var lost = Math.Min(damage, whole.Condition);
        var torn = whole with { Condition = whole.Condition - lost, TearDamage = whole.TearDamage + lost };
        var parts = graph.Parts.Select(each => each.Id == part ? torn : each);
        return Severing.Sever(new StructureGraph(graph.Keel, parts, graph.Joints), joints[0].Id, 0);
    }
}

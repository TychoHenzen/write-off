namespace WriteOff.Core.Ships;

/// <summary>Empties parts of their fluids. Like <see cref="Severing"/>, each drain returns the ship after it.</summary>
public static class Draining
{
    /// <summary>
    /// Pumps every fluid out of <paramref name="part"/>. Its materials, slag, shape and joints stay as they were.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The ship has no such part.</exception>
    public static Drained Drain(StructureGraph graph, PartId part)
    {
        var full = graph.Part(part);
        var parts = graph.Parts.Select(each => each.Id == part ? each with { Fluids = [] } : each);
        return new Drained(new StructureGraph(graph.Keel, parts, graph.Joints), part, full.Fluids);
    }
}

namespace WriteOff.Core.Ships;

/// <summary>Empties parts of their fluids. Like <see cref="Severing"/>, each drain returns the ship after it.</summary>
public static class Draining
{
    /// <summary>
    /// Pumps every fluid out of <paramref name="part"/> and out of its line: the parts joined to it, and those joined
    /// to them in turn, that hold a fluid the part before them holds. Materials, slag, shapes and joints stay as they
    /// were.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The ship has no such part.</exception>
    public static Drained Drain(StructureGraph graph, PartId part)
    {
        // ASSUMPTION: one drain empties the whole line, since #146's E15 has the player drain "a fuel line" once, and a
        // line is the run of parts joined end to end that hold the same fluid.
        var line = graph.ConnectedTo(part, (from, to) => ShareAFluid(graph.Part(from), graph.Part(to)));
        var parts = graph.Parts.Select(each => line.Contains(each.Id) ? each with { Fluids = [] } : each);
        var pumped = graph.Parts.Where(each => line.Contains(each.Id)).SelectMany(each => each.Fluids).ToList();
        return new Drained(new StructureGraph(graph.Keel, parts, graph.Joints), part, pumped);
    }

    private static bool ShareAFluid(Part one, Part other) =>
        one.Fluids.Any(held => other.Fluids.Any(fluid => fluid.Fluid == held.Fluid));
}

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
        var line = Line(graph, part);
        var parts = graph.Parts.Select(each => line.Contains(each.Id) ? each with { Fluids = [] } : each);
        var pumped = line.SelectMany(id => graph.Part(id).Fluids).ToList();
        return new Drained(new StructureGraph(graph.Keel, parts, graph.Joints), part, pumped);
    }

    // ASSUMPTION: one drain empties the whole line, since #146's E15 has the player drain "a fuel line" once, and a
    // line is the run of parts joined end to end that hold the same fluid. Parts come in the order the walk met them.
    private static List<PartId> Line(StructureGraph graph, PartId start)
    {
        var line = new List<PartId> { start };
        for (var at = 0; at < line.Count; at++)
        {
            var held = graph.Part(line[at]);
            var joined = graph.JointsOf(held.Id).Select(joint => graph.Part(joint.Other(held.Id)));
            line.AddRange(joined.Where(other => Shares(held, other)).Select(other => other.Id).Except(line).ToList());
        }

        return line;
    }

    private static bool Shares(Part held, Part other) =>
        other.Fluids.Any(fluid => held.Fluids.Any(mine => mine.Fluid == fluid.Fluid));
}

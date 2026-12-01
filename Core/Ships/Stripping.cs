using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// Takes free parts apart on the strip bench. Like <see cref="Draining"/>, each strip returns the ship after it.
/// </summary>
public static class Stripping
{
    /// <summary>
    /// Takes <paramref name="part"/> apart into its materials, which leave the ship with it. Its slag goes with the
    /// bench's waste.
    /// </summary>
    /// <exception cref="ArgumentException">The part is the keel, a joint still holds it, or it still holds fluid.
    /// </exception>
    /// <exception cref="KeyNotFoundException">The ship has no such part.</exception>
    public static Stripped Strip(StructureGraph graph, PartId part)
    {
        var whole = graph.Part(part);
        if (part == graph.Keel || graph.JointsOf(part).Count > 0 || whole.Fluids.Count > 0)
        {
            throw new ArgumentException($"Only a free, drained part can be stripped, and {part} is not.", nameof(part));
        }

        // ASSUMPTION: the bench scrapes the lance's slag off as waste, so none of it reaches a bin.
        var rest = graph.Parts.Where(each => each.Id != part);
        var materials = Assay.Of(whole.Composition, 0).Materials;
        return new Stripped(new StructureGraph(graph.Keel, rest, graph.Joints), part, materials);
    }
}

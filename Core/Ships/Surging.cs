namespace WriteOff.Core.Ships;

/// <summary>
/// The surge of a powered part that a cut frees. Like <see cref="Severing"/>, it returns the ship after it and leaves
/// the one it was given as it was.
/// </summary>
public static class Surging
{
    /// <summary>
    /// <paramref name="cut"/> after each powered part that holds electronics, and that the cut freed because it was
    /// the part's last joint, lost <paramref name="surge"/> of its condition, as a share of full condition and never
    /// more than it had left. The part keeps the loss, and it lowers no scrap. A cut that frees no such part, or a
    /// <paramref name="surge"/> of 0, comes back as it was.
    /// </summary>
    public static Severance After(Severance cut, double surge)
    {
        var freed = surge > 0 ? Freed(cut) : [];
        if (freed.Count == 0)
        {
            return cut;
        }

        var parts = cut.Graph.Parts.Select(part => freed.Contains(part.Id) ? Shocked(part, surge) : part);
        return cut with { Graph = new StructureGraph(cut.Graph.Keel, parts, cut.Graph.Joints), Surged = freed };
    }

    // The parts the cut joint held that no joint holds now, and that are powered and hold electronics.
    private static List<PartId> Freed(Severance cut) => [.. cut.Graph.Parts
        .Where(part => cut.Severed.Holds(part.Id) && cut.Graph.JointsOf(part.Id).Count == 0 && Computers.Surges(part))
        .Select(part => part.Id)];

    private static Part Shocked(Part part, double surge) =>
        part with { Condition = part.Condition - Math.Min(surge, part.Condition) };
}

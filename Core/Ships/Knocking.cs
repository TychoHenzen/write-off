namespace WriteOff.Core.Ships;

/// <summary>
/// Lowers the condition of parts that take hard knocks. Like <see cref="Draining"/>, each call returns the ship after
/// it, and the graph it was given stays as it was.
/// </summary>
public static class Knocking
{
    /// <summary>
    /// The energy of a hit, in joules: half the lighter body's mass times the closing speed squared. A body that cannot
    /// move, such as the ship clamped in the jaws, has an infinite mass.
    /// </summary>
    /// <param name="massOne">One body's mass, in kg.</param>
    /// <param name="massOther">The other body's mass, in kg.</param>
    /// <param name="closingSpeed">How fast the bodies approach each other, in m/s.</param>
    public static double Energy(double massOne, double massOther, double closingSpeed) =>
        Math.Min(massOne, massOther) * closingSpeed * closingSpeed / 2;

    /// <summary>
    /// Takes each blow's points off every part in it: a blow costs 1 point of condition per
    /// <see cref="KnockTunables.JoulesPerPoint"/> of its energy, rounded down, so a gentle touch costs nothing. A
    /// part's condition never drops below 0.
    /// </summary>
    /// <returns>The change, or null when no blow was hard enough to cost a point.</returns>
    /// <exception cref="KeyNotFoundException">A blow that costs a point names a part the ship does not have.
    /// </exception>
    public static Knocked? Hit(StructureGraph graph, IEnumerable<Blow> blows, KnockTunables tunables)
    {
        var lost = Lost(blows, tunables);
        if (lost.Count == 0)
        {
            return null;
        }

        var parts = graph.Parts.Select(each => lost.TryGetValue(each.Id, out var loss) ? Worn(each, loss) : each);
        var hit = lost.Keys.Select(graph.Part).Select(part => part.Id);
        return new Knocked(new StructureGraph(graph.Keel, parts, graph.Joints), [.. hit]);
    }

    // The condition each part loses to all the blows together, in id order. Each blow rounds down on its own.
    private static SortedDictionary<PartId, double> Lost(IEnumerable<Blow> blows, KnockTunables tunables)
    {
        var lost = new SortedDictionary<PartId, double>(Comparer<PartId>.Create(ById));
        foreach (var blow in blows)
        {
            var loss = Math.Floor(blow.Energy / tunables.JoulesPerPoint) * tunables.Point;
            foreach (var part in loss > 0 ? blow.Parts.Distinct() : [])
            {
                lost[part] = lost.GetValueOrDefault(part) + loss;
            }
        }

        return lost;
    }

    private static int ById(PartId one, PartId other) => string.CompareOrdinal(one.Value, other.Value);

    private static Part Worn(Part part, double loss) => part with { Condition = Math.Max(0, part.Condition - loss) };
}

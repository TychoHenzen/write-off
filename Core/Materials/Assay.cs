namespace WriteOff.Core.Materials;

/// <summary>How much of each material a load holds, and how much contamination (such as slag) rides along.</summary>
public sealed class Assay
{
    // Ordered by id, so a tie for the main material always breaks the same way.
    private static readonly IComparer<Material> ById =
        Comparer<Material>.Create((one, other) => string.CompareOrdinal(one.Id, other.Id));

    private readonly SortedDictionary<Material, double> _masses;

    private Assay(SortedDictionary<Material, double> masses, double contamination)
    {
        _masses = masses;
        Contamination = contamination;
    }

    /// <summary>Mass in kg that belongs to no material stream.</summary>
    public double Contamination { get; }

    /// <summary>Everything in the load, in kg.</summary>
    public double Total => _masses.Values.Sum() + Contamination;

    /// <summary>The heaviest material. Of two equal ones, the first by id wins.</summary>
    /// <exception cref="InvalidOperationException">The load holds no material.</exception>
    public Material Main => _masses.MaxBy(entry => entry.Value).Key;

    /// <summary>Each material in the load and its mass in kg, in id order.</summary>
    public IReadOnlyList<MaterialMass> Materials =>
        _masses.Select(entry => MaterialMass.Of(entry.Key, entry.Value)).ToList();

    /// <summary>Adds up a load. The same material may appear more than once.</summary>
    public static Assay Of(IEnumerable<MaterialMass> masses, double contamination)
    {
        var totals = new SortedDictionary<Material, double>(ById);
        foreach (var entry in masses)
        {
            totals[entry.Material] = totals.GetValueOrDefault(entry.Material) + entry.Mass;
        }

        return new Assay(totals, contamination);
    }

    /// <summary>The share of the load's mass that is <paramref name="material"/>, from 0 to 1.</summary>
    public double Purity(Material material) => MassOf(material) / Total;

    /// <summary>How much of the load is <paramref name="material"/>, in kg.</summary>
    public double MassOf(Material material) => _masses.GetValueOrDefault(material);
}

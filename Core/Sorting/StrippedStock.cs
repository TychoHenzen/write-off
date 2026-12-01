using WriteOff.Core.Materials;

namespace WriteOff.Core.Sorting;

/// <summary>The clean material the strip bench has sent to each bin.</summary>
public sealed class StrippedStock
{
    private readonly Dictionary<string, double> _stock = new(StringComparer.Ordinal);

    /// <summary>How much clean <paramref name="material"/> the bench has sent to its bin, in kg.</summary>
    public double MassOf(Material material) => _stock.GetValueOrDefault(material.Id);

    /// <summary>Sends each material to its bin.</summary>
    public void Add(IEnumerable<MaterialMass> materials)
    {
        foreach (var entry in materials)
        {
            _stock[entry.MaterialId] = _stock.GetValueOrDefault(entry.MaterialId) + entry.Mass;
        }
    }
}

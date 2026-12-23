namespace WriteOff.Core.Sorting;

/// <summary>What the shredder has sent to the bins, which the bins add to the pieces they hold.</summary>
public sealed class ShredderStock
{
    private readonly SortedDictionary<string, ShreddedLot> _bins = new(StringComparer.Ordinal);

    /// <summary>What the shredder left in the bin of <paramref name="materialId"/>, or nothing.</summary>
    public ShreddedLot Of(string materialId) => _bins.GetValueOrDefault(materialId);

    /// <summary>Each bin that holds some, in material id order.</summary>
    public IReadOnlyList<ShreddedBin> Contents => [.. _bins.Select(bin => new ShreddedBin(bin.Key, bin.Value))];

    /// <summary>Adds each lot to its bin.</summary>
    public void Add(IEnumerable<ShreddedBin> batch)
    {
        foreach (var entry in batch)
        {
            _bins[entry.MaterialId] = Of(entry.MaterialId).Plus(entry.Lot);
        }
    }
}

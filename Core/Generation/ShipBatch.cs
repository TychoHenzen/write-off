namespace WriteOff.Core.Generation;

/// <summary>The seeds the batch preview shows side by side.</summary>
public static class ShipBatch
{
    // ASSUMPTION: the batch starts at the seed the bay builds, because nothing says which seeds it shows.
    public static IReadOnlyList<BatchEntry> Of(GeneratorTunables tunables) =>
        [.. Enumerable.Range(tunables.Seed, tunables.BatchSize).Select(seed => new BatchEntry(seed))];
}

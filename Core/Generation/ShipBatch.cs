using System.Globalization;

namespace WriteOff.Core.Generation;

/// <summary>The seeds the batch preview shows side by side.</summary>
public static class ShipBatch
{
    // ASSUMPTION: the batch starts at the seed the bay builds, because nothing says which seeds it shows.
    public static IReadOnlyList<BatchEntry> Of(GeneratorTunables tunables) =>
        [.. Enumerable.Range(tunables.Seed, tunables.BatchSize).Select(seed => Entry(seed, tunables))];

    private static BatchEntry Entry(int seed, GeneratorTunables tunables)
    {
        var ship = TryGenerate(seed, tunables);
        var stats = ship is null ? "Failed" : Stats(ship, tunables);
        var label = string.Create(CultureInfo.InvariantCulture, $"Seed {seed}\n{stats}");
        return new BatchEntry(seed, label) { Failed = ship is null };
    }

    /// <summary>The seed's ship, or null when every ship the seed gave broke a rule.</summary>
    private static GeneratedShip? TryGenerate(int seed, GeneratorTunables tunables)
    {
        try
        {
            return ShipGenerator.Generate(seed, tunables);
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    private static string Stats(GeneratedShip ship, GeneratorTunables tunables)
    {
        var definition = GeneratedShipAssembly.Define(ship, tunables);
        var mass = definition.Parts.Sum(part => part.Mass);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"""
            {ship.Stats.Nameplate}
            {mass:N0} kg, {definition.Parts.Count} parts
            {tunables.Value.WorthOf(definition):N0} cr, {ship.Stats.Rejected} rejected
            """).ReplaceLineEndings("\n");
    }
}

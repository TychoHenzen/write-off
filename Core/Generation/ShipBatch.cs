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
        GeneratedShip ship;
        try
        {
            ship = ShipGenerator.Generate(seed, tunables);
        }
        catch (InvalidDataException)
        {
            return new BatchEntry(seed, string.Create(CultureInfo.InvariantCulture, $"Seed {seed}\nFailed"));
        }

        var definition = GeneratedShipAssembly.Define(ship, tunables);
        var mass = definition.Parts.Sum(part => part.Mass);
        var label = string.Create(
            CultureInfo.InvariantCulture,
            $"""
            Seed {seed}
            {ship.Stats.Nameplate}
            {mass:N0} kg, {definition.Parts.Count} parts
            {tunables.Value.WorthOf(definition):N0} cr, {ship.Stats.Rejected} rejected
            """).ReplaceLineEndings("\n");
        return new BatchEntry(seed, label);
    }
}

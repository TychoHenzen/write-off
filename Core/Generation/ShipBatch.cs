using System.Globalization;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The seeds the batch preview shows side by side.</summary>
public static class ShipBatch
{
    // ASSUMPTION: the batch starts at the seed the bay builds, because nothing says which seeds it shows.
    public static IReadOnlyList<BatchEntry> Of(GeneratorTunables tunables) =>
        [.. Enumerable.Range(tunables.Seed, tunables.BatchSize).Select(seed => Entry(seed, tunables))];

    private static BatchEntry Entry(int seed, GeneratorTunables tunables)
    {
        if (TryGenerate(seed, tunables) is not { } ship)
        {
            return new BatchEntry(seed, Label(seed, "Failed"));
        }

        var definition = GeneratedShipAssembly.Define(ship, tunables);
        var label = Label(seed, Stats(ship.Stats, definition, tunables.Value));
        return new BatchEntry(seed, label) { Ship = definition };
    }

    private static string Label(int seed, string words) =>
        string.Create(CultureInfo.InvariantCulture, $"Seed {seed}\n{words}");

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

    private static string Stats(ShipStats stats, ShipDefinition definition, ValueTunables value)
    {
        var mass = definition.Parts.Sum(part => part.Mass());
        return string.Create(
            CultureInfo.InvariantCulture,
            $"""
            {stats.Nameplate}
            {mass:N0} kg, {definition.Parts.Count} parts
            {value.WorthOf(definition):N0} cr, {stats.Rejected} rejected
            """).ReplaceLineEndings("\n");
    }
}

using System.Globalization;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The seeds the batch preview shows side by side.</summary>
public static class ShipBatch
{
    // ASSUMPTION: the batch starts at the seed the bay builds, because nothing says which seeds it shows.
    public static IReadOnlyList<BatchEntry> Of(GeneratorTunables tunables) =>
        [.. Enumerable.Range(tunables.Seed, tunables.BatchSize).Select(seed => Entry(seed, tunables))];

    /// <summary>
    /// The first seeds from the bay's own whose ship has <paramref name="role"/>, looking through at most
    /// <see cref="GeneratorTunables.BatchScan"/> seeds. A seed whose rebuilt ship has another role is left out, and so
    /// is a seed that gives no ship, so every card shows a ship of the role.
    /// </summary>
    public static IReadOnlyList<BatchEntry> Of(GeneratorTunables tunables, ShipRole role) =>
    [
        .. Enumerable.Range(tunables.Seed, tunables.BatchScan)
            .Where(seed => tunables.Roles.Of(seed) == role)
            .Select(seed => Entry(seed, tunables))
            .Where(entry => !entry.Failed && entry.Role == role)
            .Take(tunables.BatchSize),
    ];

    /// <summary>
    /// The role the preview shows after <paramref name="role"/>: null (every role) goes to the first role, each role to
    /// the next, and the last role back to null.
    /// </summary>
    public static ShipRole? RoleAfter(ShipRole? role)
    {
        var roles = Enum.GetValues<ShipRole>();
        var next = role is { } now ? Array.IndexOf(roles, now) + 1 : 0;
        return next < roles.Length ? roles[next] : null;
    }

    private static BatchEntry Entry(int seed, GeneratorTunables tunables)
    {
        if (TryGenerate(seed, tunables) is not { } ship)
        {
            return new BatchEntry(seed, Label($"Seed {seed}", "Failed"));
        }

        var definition = GeneratedShipAssembly.Define(ship, tunables);
        var heading = $"Seed {seed}, {Wording.Words(ship.Stats.Role)}";
        var label = Label(heading, Stats(ship.Stats, definition, tunables.Value));
        return new BatchEntry(seed, label) { Ship = definition, Role = ship.Stats.Role };
    }

    private static string Label(string heading, string words) =>
        string.Create(CultureInfo.InvariantCulture, $"{heading}\n{words}");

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
        var mass = definition.Mass();
        return string.Create(
            CultureInfo.InvariantCulture,
            $"""
            {stats.Nameplate}
            {mass:N0} kg, {definition.Parts.Count} parts
            {value.WorthOf(definition):N0} cr, {stats.Rejected} rejected
            """).ReplaceLineEndings("\n");
    }
}

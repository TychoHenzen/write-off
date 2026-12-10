namespace WriteOff.Core.Generation;

/// <summary>How likely each event of a ship's service life is, read from <c>Data/generator.json</c>.</summary>
public sealed record HistoryTunables
{
    /// <summary>
    /// The chance, from 0 to 1, that a hauler had a fire in engineering. ASSUMPTION: half of all haulers had one,
    /// because nothing yet says how often a hauler burned.
    /// </summary>
    public required float FireChance { get; init; }

    internal IEnumerable<string> Problems() =>
        FireChance is < 0 or > 1 ? ["history.fire_chance must be from 0 to 1"] : [];
}

namespace WriteOff.Core.Scanning;

/// <summary>A kind of part a close pass counts as a hazard, read from <c>Data/scanning.json</c>.</summary>
public sealed record HazardTunables
{
    /// <summary>The look of the parts of this kind, such as <c>fuel-tank</c>.</summary>
    public required string Look { get; init; }

    /// <summary>What the close pass calls the hazard, such as <c>fuel</c>.</summary>
    public required string Name { get; init; }

    internal IEnumerable<string> Problems(int number) =>
        Look.Length == 0 || Name.Length == 0 ? [$"hazards[{number}] needs a look and a name"] : [];
}

namespace WriteOff.Core.Saves;

/// <summary>Which ship the bay was fitted out for, enough to build it again as it was made.</summary>
public sealed record SavedShip
{
    /// <summary>The seed asked of the generator, or null for a hand-built ship.</summary>
    public int? Seed { get; init; }

    /// <summary>The file of a hand-built ship, or empty for a generated hauler.</summary>
    public required string File { get; init; }

    /// <summary>What the validation pass read out, with the value that hits in tow left.</summary>
    public required string Readout { get; init; }
}

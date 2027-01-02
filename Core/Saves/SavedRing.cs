namespace WriteOff.Core.Saves;

/// <summary>The wrecks adrift in the ring, and the seed the next one the tug brings comes from.</summary>
public sealed record SavedRing
{
    public required int NextSeed { get; init; }

    public required IReadOnlyList<SavedWreck> Wrecks { get; init; }

    /// <summary>Whether saved wreck positions already use the curved annular coordinates.</summary>
    public bool Curved { get; init; }
}

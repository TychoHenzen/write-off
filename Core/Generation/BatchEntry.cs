namespace WriteOff.Core.Generation;

/// <summary>One seed of the batch preview and the words that describe its ship.</summary>
public sealed record BatchEntry(int Seed, string Label)
{
    /// <summary>Whether the seed gave no ship, so that it has none to dock.</summary>
    public bool Failed { get; init; }
}

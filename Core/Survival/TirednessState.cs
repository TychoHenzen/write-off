namespace WriteOff.Core.Survival;

/// <summary>How far the player's tiredness and its waves have run, in seconds, as a save keeps them.</summary>
public sealed record TirednessState
{
    public required double TiredSeconds { get; init; }

    public required double WaveSeconds { get; init; }
}

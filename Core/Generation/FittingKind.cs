namespace WriteOff.Core.Generation;

/// <summary>What a switch-off point on a cable or pipe is.</summary>
public enum FittingKind
{
    /// <summary>Cuts the power in a cable.</summary>
    Breaker,

    /// <summary>Shuts the flow in a pipe.</summary>
    Valve,
}

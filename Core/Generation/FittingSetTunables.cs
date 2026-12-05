namespace WriteOff.Core.Generation;

/// <summary>The breaker and the valve a hauler carries.</summary>
public sealed record FittingSetTunables
{
    public required FittingTunables Breaker { get; init; }

    public required FittingTunables Valve { get; init; }

    internal IEnumerable<string> Problems() =>
        Breaker.Problems("fittings.breaker").Concat(Valve.Problems("fittings.valve"));
}

namespace WriteOff.Core.Generation;

/// <summary>One breaker or valve to be put in, and its number among the ship's fittings.</summary>
internal readonly record struct FittingMount(ShipFitting Fitting, int Number)
{
    public string Id => string.Concat(
        this.Fitting.Kind.ToString().ToLowerInvariant(), this.Number.ToString(null, null));
}

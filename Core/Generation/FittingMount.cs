using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>One breaker or valve to be put in, and its number among the ship's fittings.</summary>
internal readonly record struct FittingMount(ShipFitting Fitting, int Number)
{
    public string Id => string.Concat(
        this.Fitting.Kind.ToString().ToLowerInvariant(), this.Number.ToString(null, null));

    /// <summary>The fitting's label as a sign at <paramref name="at"/>, or none when it is unmarked.</summary>
    public IReadOnlyList<PartSign> Signs(Vector3 at, SignFacing facing) =>
        this.Fitting.Label.Length > 0 ? [new PartSign(this.Fitting.Label, at, facing)] : [];
}

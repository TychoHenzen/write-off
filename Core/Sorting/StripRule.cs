using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// How long the strip bench works on a part: the setup time, then the part's mass over the rate.
/// </summary>
public sealed record StripRule
{
    /// <summary>How long setting a part up on the bench takes, in seconds.</summary>
    public required float Setup { get; init; }

    /// <summary>How fast the bench takes a part apart, in kg per second.</summary>
    public required float Rate { get; init; }

    /// <summary>How long stripping <paramref name="piece"/> takes, in seconds.</summary>
    public float Seconds(Piece piece) => Setup + (float)(piece.Mass / Rate);

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("strip_bench.setup", Setup).Concat(TuningChecks.Positive("strip_bench.rate", Rate));
}

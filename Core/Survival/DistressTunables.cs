using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>What the rescue after a distress call costs, read from <c>Data/distress.json</c>.</summary>
public sealed record DistressTunables : ITunables
{
    /// <summary>How much of each store the rescue takes, as a fraction of it. The GDD says 10% (GDD.md:368).</summary>
    public required double SupplyLossFraction { get; init; }

    /// <summary>
    /// The fewest days of its own daily use that a store holds once the rescue is over, so the player wakes with some
    /// grace. The GDD says 2 days (docs/GDD.md:368).
    /// </summary>
    public required double MinimumDays { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("supply_loss_fraction", SupplyLossFraction)
            .Concat(TuningChecks.Positive("minimum_days", MinimumDays));
}

using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>What the rescue after a distress call costs, read from <c>Data/distress.json</c>.</summary>
public sealed record DistressTunables : ITunables
{
    /// <summary>How much of each store the rescue takes, as a fraction of it. The GDD says 10% (docs/GDD.md:368).</summary>
    public required double SupplyLossFraction { get; init; }

    public IEnumerable<string> Problems() => TuningChecks.Positive("supply_loss_fraction", SupplyLossFraction);
}

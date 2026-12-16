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

    /// <summary>
    /// How long the player lives on suit air once the station's air is gone, in seconds of play, before the rescue
    /// comes. Design decision 3 of #147 sets about 10 minutes.
    /// </summary>
    public required double SuitAirSeconds { get; init; }

    /// <summary>
    /// The hours of suit air the supplies panel shows for a full suit, which the countdown then runs down over
    /// <see cref="SuitAirSeconds"/> of play. Design decision 3 of #147 calls 3 hours a starting value.
    /// </summary>
    public required double SuitAirHours { get; init; }

    /// <summary>
    /// The minutes the supplies panel shows when the debug input <c>dev_suit_air_low</c> drops the suit air to its
    /// last stretch, so the rescue comes after a few seconds of play. Example E15 of #147 says 3.
    /// </summary>
    public required double SuitAirLowMinutes { get; init; }

    /// <summary>
    /// How long the rescue's notice stays on the screen, in seconds of play. Its lines take about 8 seconds to read.
    /// </summary>
    public required double NoticeSeconds { get; init; }

    /// <summary>
    /// The days of food and water the debug input <c>dev_stores_20_days</c> sets the stores to. Its name says 20.
    /// </summary>
    public required double StoresDays { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("supply_loss_fraction", SupplyLossFraction)
            .Concat(TuningChecks.Positive("minimum_days", MinimumDays))
            .Concat(TuningChecks.Positive("suit_air_seconds", SuitAirSeconds))
            .Concat(TuningChecks.Positive("suit_air_hours", SuitAirHours))
            .Concat(TuningChecks.Positive("suit_air_low_minutes", SuitAirLowMinutes))
            .Concat(TuningChecks.Positive("notice_seconds", NoticeSeconds))
            .Concat(TuningChecks.Positive("stores_days", StoresDays));
}

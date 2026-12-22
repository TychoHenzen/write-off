using WriteOff.Core.Tuning;

namespace WriteOff.Core.Trade;

/// <summary>How selling a great deal of one stream in one call pushes its price down, and how it recovers.</summary>
public sealed record MarketTunables
{
    /// <summary>
    /// The kilograms of one stream, sold in one call, that take <see cref="FloodDrop"/> off its price. The GDD gives
    /// 20 tonnes of steel (docs/GDD.md:242).
    /// </summary>
    public required double FloodKilograms { get; init; }

    /// <summary>The share of a price that <see cref="FloodKilograms"/> take off it, from 0 to 1.</summary>
    // ASSUMPTION: the GDD says only that 20 tonnes "depresses" the price, so a flood of that size takes 40% off.
    public required double FloodDrop { get; init; }

    /// <summary>The days a depressed price takes to climb back after the call. The GDD says a week.</summary>
    public required int RecoveryDays { get; init; }

    /// <summary>The least share of its price a buyer pays however much is sold to it, from 0 to 1.</summary>
    public required double FloorShare { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("market.flood_kilograms", FloodKilograms)
            .Concat(TuningChecks.Positive("market.flood_drop", FloodDrop))
            .Concat(TuningChecks.Positive("market.recovery_days", RecoveryDays))
            .Concat(TuningChecks.Positive("market.floor_share", FloorShare))
            .Concat(FloodDrop <= 1 ? [] : [$"market.flood_drop must be at most 1, was {FloodDrop}"])
            .Concat(FloorShare < 1 ? [] : [$"market.floor_share must be below 1, was {FloorShare}"]);
}

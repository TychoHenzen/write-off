using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The breaker and the valve a ship carries, and what a maker that hides its junction boxes adds.</summary>
public sealed record FittingSetTunables
{
    public required FittingTunables Breaker { get; init; }

    public required FittingTunables Valve { get; init; }

    /// <summary>The box where a room's wiring meets.</summary>
    public required FittingTunables JunctionBox { get; init; }

    /// <summary>The width of the strip of ceiling trim that covers a junction box, in metres.</summary>
    public required float CeilingTrimWidth { get; init; }

    internal IEnumerable<string> Problems() =>
        Breaker.Problems("fittings.breaker").Concat(Valve.Problems("fittings.valve"))
            .Concat(JunctionBox.Problems("fittings.junction_box"))
            .Concat(TuningChecks.Positive("fittings.ceiling_trim_width", CeilingTrimWidth));
}

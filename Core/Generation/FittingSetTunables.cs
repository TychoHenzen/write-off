using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The breaker and the valve a ship carries, and what a maker that hides its junction boxes adds.</summary>
public sealed record FittingSetTunables
{
    public required FittingTunables Breaker { get; init; }

    public required FittingTunables Valve { get; init; }

    /// <summary>The box where a room's wiring meets.</summary>
    public required FittingTunables JunctionBox { get; init; }

    /// <summary>The lid that closes the underside of a junction box, in a colour of its own.</summary>
    public required LidTunables JunctionLid { get; init; }

    /// <summary>
    /// One stub of cable out of each side of a junction box: its length along X and its thickness, the cable's ends
    /// that the wiring of the room runs on from.
    /// </summary>
    public required FittingTunables JunctionStub { get; init; }

    /// <summary>The width of the strip of ceiling trim that covers a junction box, in metres.</summary>
    public required float CeilingTrimWidth { get; init; }

    internal IEnumerable<string> Problems() =>
        Breaker.Problems("fittings.breaker").Concat(Valve.Problems("fittings.valve"))
            .Concat(JunctionBox.Problems("fittings.junction_box"))
            .Concat(JunctionLid.Problems("fittings.junction_lid"))
            .Concat(JunctionStub.Problems("fittings.junction_stub"))
            .Concat(TuningChecks.Positive("fittings.ceiling_trim_width", CeilingTrimWidth));
}

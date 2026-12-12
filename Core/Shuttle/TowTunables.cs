using WriteOff.Core.Tuning;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's tow beam, from <c>Data/towing.json</c>.</summary>
public sealed record TowTunables : ITunables
{
    /// <summary>How much spin one pulsed beam shot takes off a tumbling wreck, in rad/s.</summary>
    public required float PulseDespin { get; init; }

    public IEnumerable<string> Problems() => TuningChecks.Positive("pulse_despin", PulseDespin);
}

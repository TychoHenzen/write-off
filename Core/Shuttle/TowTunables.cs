using WriteOff.Core.Tuning;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's tow beam, from <c>Data/towing.json</c>.</summary>
public sealed record TowTunables : ITunables
{
    /// <summary>How much spin one pulsed beam shot takes off a tumbling wreck, in rad/s.</summary>
    public required float PulseDespin { get; init; }

    /// <summary>How hard the beam pulls a wreck back for each metre it is stretched, in N/m.</summary>
    public required float Stiffness { get; init; }

    /// <summary>The strongest pull the beam gives, in newtons, however far it is stretched.</summary>
    public required float MaxPull { get; init; }

    /// <summary>How much of the heat gauge each second of towing fills, where 1 is a full gauge.</summary>
    public required float HeatRate { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("pulse_despin", PulseDespin)
            .Concat(TuningChecks.Positive("stiffness", Stiffness))
            .Concat(TuningChecks.Positive("max_pull", MaxPull))
            .Concat(TuningChecks.Positive("heat_rate", HeatRate));
}

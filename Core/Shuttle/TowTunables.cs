using WriteOff.Core.Tuning;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's tow beam, from <c>Data/towing.json</c>.</summary>
public sealed record TowTunables : ITunables
{
    /// <summary>How much spin one pulsed beam shot takes off a tumbling wreck, in rad/s.</summary>
    public required float PulseDespin { get; init; }

    /// <summary>How hard the beam pulls a wreck back for each metre it is stretched, in N/m.</summary>
    public required float Stiffness { get; init; }

    /// <summary>How hard the beam holds a wreck back for each m/s it moves against the shuttle, in N per m/s.</summary>
    public required float Damping { get; init; }

    /// <summary>The strongest pull the beam gives, in newtons, however far it is stretched.</summary>
    public required float MaxPull { get; init; }

    /// <summary>How much of the heat gauge each second of towing fills, where 1 is a full gauge.</summary>
    public required float HeatRate { get; init; }

    /// <summary>How much of the heat gauge each second without a wreck in tow empties, where 1 is full.</summary>
    public required float CoolRate { get; init; }

    /// <summary>How far ahead of the shuttle the beam holds the middle of the wreck, in metres.</summary>
    public required float HoldDistance { get; init; }

    /// <summary>How far from the shuttle the middle of a wreck may be for the beam to lock on it, in metres.</summary>
    public required float LockReach { get; init; }

    /// <summary>How fast a wreck has to hit something for it to crush parts, in m/s.</summary>
    public required float CrushSpeed { get; init; }

    /// <summary>How far from where a wreck is hit parts are crushed, for each m/s of the hit, in metres.</summary>
    public required float CrushReach { get; init; }

    /// <summary>The share of a part's worth that is left once the part is crushed, from 0 to 1.</summary>
    public required double CrushedWorth { get; init; }

    /// <summary>The share of its thickness that a crushed part keeps, from 0 to 1.</summary>
    public required float CrushedThickness { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("pulse_despin", PulseDespin)
            .Concat(TuningChecks.Positive("stiffness", Stiffness))
            .Concat(TuningChecks.Positive("damping", Damping))
            .Concat(TuningChecks.Positive("max_pull", MaxPull))
            .Concat(TuningChecks.Positive("heat_rate", HeatRate))
            .Concat(TuningChecks.Positive("cool_rate", CoolRate))
            .Concat(TuningChecks.Positive("hold_distance", HoldDistance))
            .Concat(TuningChecks.Positive("lock_reach", LockReach))
            .Concat(TuningChecks.Positive("crush_speed", CrushSpeed))
            .Concat(TuningChecks.Positive("crush_reach", CrushReach))
            .Concat(CrushedWorth is >= 0 and <= 1 ? [] : ["crushed_worth must be from 0 to 1"])
            .Concat(CrushedThickness is > 0 and <= 1 ? [] : ["crushed_thickness must be above 0 and at most 1"]);
}

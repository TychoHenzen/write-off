using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>What the hazards of a cut do, read from <c>Data/hazards.json</c>.</summary>
public sealed record HazardTunables : ITunables
{
    /// <summary>How fast a blowout throws what it catches, in metres a second.</summary>
    public required float BlastSpeed { get; init; }

    /// <summary>How far from the cut a blowout still shoves what floats outside the room, in metres.</summary>
    public required float BlastReach { get; init; }

    /// <summary>How long the air of a blowout keeps rushing out of the cut, in seconds.</summary>
    public required float JetSeconds { get; init; }

    /// <summary>How long the fire of a live cut keeps burning at the cut, in seconds.</summary>
    public required float FireSeconds { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("blast_speed", BlastSpeed)
            .Concat(TuningChecks.Positive("blast_reach", BlastReach))
            .Concat(TuningChecks.Positive("jet_seconds", JetSeconds))
            .Concat(TuningChecks.Positive("fire_seconds", FireSeconds));
}

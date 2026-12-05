using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The beam that runs the ship's length under the rooms, which the beams hold.</summary>
public sealed record KeelTunables
{
    /// <summary>The width and height of its square cross-section, in metres.</summary>
    public required float Size { get; init; }

    /// <summary>In kilograms per metre of length.</summary>
    public required double MassPerMetre { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("keel.size", Size).Concat(TuningChecks.Positive("keel.mass_per_metre", MassPerMetre));
}

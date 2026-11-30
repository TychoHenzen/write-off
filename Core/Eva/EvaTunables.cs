using WriteOff.Core.Tuning;

namespace WriteOff.Core.Eva;

/// <summary>The suit's thrusters and the mouse look, read from <c>Data/eva.json</c>.</summary>
public sealed record EvaTunables : ITunables
{
    /// <summary>Acceleration from full thrust along one axis, in m/s^2.</summary>
    public required float ThrustAcceleration { get; init; }

    /// <summary>The speed past which the suit computer stops adding thrust, in m/s.</summary>
    public required float TopSpeed { get; init; }

    /// <summary>Deceleration while the brake is held, in m/s^2.</summary>
    public required float BrakeDeceleration { get; init; }

    /// <summary>Roll rate at full roll input, in rad/s.</summary>
    public required float RollRate { get; init; }

    /// <summary>Turn per pixel of mouse travel, in radians.</summary>
    public required float LookSensitivity { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("thrust_acceleration", ThrustAcceleration)
            .Concat(TuningChecks.Positive("top_speed", TopSpeed))
            .Concat(TuningChecks.Positive("brake_deceleration", BrakeDeceleration))
            .Concat(TuningChecks.Positive("roll_rate", RollRate))
            .Concat(TuningChecks.Positive("look_sensitivity", LookSensitivity));
}

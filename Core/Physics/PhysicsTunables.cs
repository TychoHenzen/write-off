using WriteOff.Core.Tuning;

namespace WriteOff.Core.Physics;

/// <summary>The bay's physics budget, read from <c>Data/physics.json</c>.</summary>
public sealed record PhysicsTunables : ITunables
{
    /// <summary>
    /// The most free pieces that may be awake at once. Past it, <see cref="ActiveBodyBudget"/> puts some to sleep.
    /// </summary>
    public required int ActiveBodyCap { get; init; }

    public IEnumerable<string> Problems() => TuningChecks.Positive("active_body_cap", ActiveBodyCap);
}

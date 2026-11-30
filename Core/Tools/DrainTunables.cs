using WriteOff.Core.Tuning;

namespace WriteOff.Core.Tools;

/// <summary>The drain kit's numbers: a draining takes the hookup time, then the fluid's mass over the rate.</summary>
public sealed record DrainTunables
{
    /// <summary>How long coupling the hose to a part takes, in seconds.</summary>
    public required float Hookup { get; init; }

    /// <summary>How fast the pump moves fluid, in kg per second.</summary>
    public required float Rate { get; init; }

    /// <summary>Each problem, with its name under <paramref name="prefix"/>.</summary>
    public IEnumerable<string> Problems(string prefix) =>
        TuningChecks.Positive($"{prefix}.hookup", Hookup).Concat(TuningChecks.Positive($"{prefix}.rate", Rate));
}

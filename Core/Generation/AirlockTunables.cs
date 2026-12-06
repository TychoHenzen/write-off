using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The small room that sticks out of a crewed module's starboard side, with a hatch at its end.</summary>
public sealed record AirlockTunables
{
    /// <summary>How far it sticks out from the module's side, in metres.</summary>
    public required float Depth { get; init; }

    /// <summary>In metres above the deck.</summary>
    public required float Height { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("airlock.depth", Depth).Concat(TuningChecks.Positive("airlock.height", Height));
}

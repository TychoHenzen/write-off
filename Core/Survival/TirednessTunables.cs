using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>How tiredness builds and how its waves come, read from <c>Data/tiredness.json</c>.</summary>
public sealed record TirednessTunables : ITunables
{
    /// <summary>
    /// How long the player stays awake before mild tiredness starts, in seconds.
    /// ASSUMPTION: the GDD gives no hours; a night's sleep is 7 to 8 hours, so mild tiredness shows after 14 awake.
    /// </summary>
    public required double MildAfterSeconds { get; init; }

    /// <summary>
    /// How long mild tiredness lasts before its first wave is announced, in seconds.
    /// ASSUMPTION: the GDD says only that waves come, so the first one is five minutes after tiredness starts.
    /// </summary>
    public required double MildClearSeconds { get; init; }

    /// <summary>
    /// How long before a wave the player is warned, in seconds.
    /// ASSUMPTION: the GDD says "a few seconds" (docs/GDD.md:358), so the warning is 5 seconds.
    /// </summary>
    public required double AnnounceSeconds { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("mild_after_seconds", MildAfterSeconds)
            .Concat(TuningChecks.Positive("mild_clear_seconds", MildClearSeconds))
            .Concat(TuningChecks.Positive("announce_seconds", AnnounceSeconds));
}

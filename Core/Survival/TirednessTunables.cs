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
    /// How long the player stays awake before severe tiredness starts, in seconds.
    /// ASSUMPTION: the GDD gives no hours, so severe tiredness shows after a full day awake, 24 hours.
    /// </summary>
    public required double SevereAfterSeconds { get; init; }

    /// <summary>
    /// How long mild tiredness stays clear before a wave is announced, in seconds: after tiredness starts and after
    /// each wave.
    /// ASSUMPTION: the GDD says only that waves come, so a mild wave comes every five minutes or so.
    /// </summary>
    public required double MildClearSeconds { get; init; }

    /// <summary>
    /// How long before a wave the player is warned, in seconds.
    /// ASSUMPTION: the GDD says "a few seconds" (docs/GDD.md:358), so the warning is 5 seconds.
    /// </summary>
    public required double AnnounceSeconds { get; init; }

    /// <summary>
    /// How long a mild wave lasts, in seconds.
    /// ASSUMPTION: the GDD says each wave is short and sluggish controls last "a few seconds", so 4 seconds.
    /// </summary>
    public required double MildWaveSeconds { get; init; }

    /// <summary>
    /// How much of its normal response the player's controls keep during a mild wave, as a fraction of 1.
    /// ASSUMPTION: the GDD says "sluggish" and gives no number, so the controls keep half.
    /// </summary>
    public required double MildWaveResponse { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("mild_after_seconds", MildAfterSeconds)
            .Concat(TuningChecks.Positive("severe_after_seconds", SevereAfterSeconds))
            .Concat(TuningChecks.Positive("mild_clear_seconds", MildClearSeconds))
            .Concat(TuningChecks.Positive("announce_seconds", AnnounceSeconds))
            .Concat(TuningChecks.Positive("mild_wave_seconds", MildWaveSeconds))
            .Concat(TuningChecks.Positive("mild_wave_response", MildWaveResponse));
}

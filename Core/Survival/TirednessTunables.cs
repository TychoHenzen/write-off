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
    /// How long the player stays awake before heavy tiredness starts, in seconds.
    /// ASSUMPTION: the GDD gives no hours, so heavy tiredness shows after 19 hours awake, between mild and severe.
    /// </summary>
    public required double HeavyAfterSeconds { get; init; }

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
    /// How long a wave lasts, in seconds, at every level.
    /// ASSUMPTION: the GDD says each wave is short and sluggish controls last "a few seconds", so 4 seconds.
    /// </summary>
    public required double MildWaveSeconds { get; init; }

    /// <summary>
    /// How much of its normal response the player's controls keep during a wave, as a fraction of 1.
    /// ASSUMPTION: the GDD says "sluggish" and gives no number, so the controls keep half.
    /// </summary>
    public required double MildWaveResponse { get; init; }

    /// <summary>
    /// How far a heavy wave takes the player's hand off the crosshair at its worst, in radians.
    /// ASSUMPTION: the GDD says "drifts" (docs/GDD.md:355) and gives no angle, so 0.15 rad, about 9 degrees, which
    /// is a cut moved clear off its mark from a few metres away.
    /// </summary>
    public required double HeavyDriftRadians { get; init; }

    /// <summary>
    /// How long the view takes to soften fully or to clear again, in seconds, whenever the wave's own build-up does
    /// not set it: when a wave ends and when the player dozes off.
    /// ASSUMPTION: the GDD gives no time; under a second reads as a blink and not as a cut.
    /// </summary>
    public required double ViewEaseSeconds { get; init; }

    /// <summary>
    /// How long one slow breath takes, as the view's darkened edge swells and shrinks, in seconds.
    /// ASSUMPTION: the GDD says "your breathing slows" (docs/GDD.md:358) and gives no rate, so a breath takes 6 s.
    /// </summary>
    public required double BreathSeconds { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("mild_after_seconds", MildAfterSeconds)
            .Concat(TuningChecks.Positive("heavy_after_seconds", HeavyAfterSeconds))
            .Concat(TuningChecks.Positive("severe_after_seconds", SevereAfterSeconds))
            .Concat(LevelsOutOfOrder())
            .Concat(TuningChecks.Positive("mild_clear_seconds", MildClearSeconds))
            .Concat(TuningChecks.Positive("announce_seconds", AnnounceSeconds))
            .Concat(TuningChecks.Positive("mild_wave_seconds", MildWaveSeconds))
            .Concat(TuningChecks.Positive("mild_wave_response", MildWaveResponse))
            .Concat(TuningChecks.Positive("heavy_drift_radians", HeavyDriftRadians))
            .Concat(TuningChecks.Positive("view_ease_seconds", ViewEaseSeconds))
            .Concat(TuningChecks.Positive("breath_seconds", BreathSeconds));

    private IEnumerable<string> LevelsOutOfOrder()
    {
        if (!(MildAfterSeconds < HeavyAfterSeconds && HeavyAfterSeconds < SevereAfterSeconds))
        {
            yield return "mild_after_seconds, heavy_after_seconds and severe_after_seconds must rise in that order";
        }
    }
}

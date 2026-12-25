using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>
/// How the player's supplies and morale change their tiredness, read as the <c>wellbeing</c> part of
/// <c>Data/tiredness.json</c>.
/// </summary>
public sealed record WellbeingTunables
{
    /// <summary>
    /// How many more seconds of tiredness a second awake adds while the station's food store is gone. It adds to the
    /// hard-work extra.
    /// ASSUMPTION: the GDD says tiredness builds faster without food and gives no rate, so no food tires 1.5 times as
    /// fast.
    /// </summary>
    public required double NoFoodExtra { get; init; }

    /// <summary>
    /// How many more seconds of tiredness a second awake adds while the station's water store is gone.
    /// ASSUMPTION: the GDD says thirst works faster and harder than hunger (docs/GDD.md:366), so no water tires twice
    /// as fast, and with no food either, 2.5 times.
    /// </summary>
    public required double NoWaterExtra { get; init; }

    /// <summary>
    /// How many seconds later each point of morale moves every tiredness level, and sooner for each point below 0.
    /// ASSUMPTION: the GDD says morale delays when tiredness starts to show and gives no size, so a point is a minute.
    /// </summary>
    public required double MoraleSecondsPerPoint { get; init; }

    /// <summary>
    /// The most seconds that morale moves the tiredness levels later or sooner. It must stay below the first level.
    /// ASSUMPTION: unlimited morale would stop the player from ever tiring, so the move stops at 10 minutes.
    /// </summary>
    public required double MoraleMaxSeconds { get; init; }

    /// <summary>One message per unusable value, given the seconds the first level starts after.</summary>
    public IEnumerable<string> Problems(double mildAfterSeconds) =>
        TuningChecks.Positive("wellbeing.no_food_extra", NoFoodExtra)
            .Concat(TuningChecks.Positive("wellbeing.no_water_extra", NoWaterExtra))
            .Concat(TuningChecks.Positive("wellbeing.morale_seconds_per_point", MoraleSecondsPerPoint))
            .Concat(TuningChecks.Positive("wellbeing.morale_max_seconds", MoraleMaxSeconds))
            .Concat(MoraleReachesFirstLevel(mildAfterSeconds));

    private IEnumerable<string> MoraleReachesFirstLevel(double mildAfterSeconds)
    {
        if (!(MoraleMaxSeconds < mildAfterSeconds))
        {
            yield return "wellbeing.morale_max_seconds must be below mild_after_seconds";
        }
    }
}

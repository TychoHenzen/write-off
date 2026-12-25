namespace WriteOff.Core.Survival;

/// <summary>
/// What the player's supplies and morale do to their tiredness. The default is a player with food and water in store
/// and no morale gained or lost.
/// </summary>
/// <param name="FoodGone">Whether the station's food store is gone.</param>
/// <param name="WaterGone">Whether the station's water store is gone.</param>
/// <param name="Morale">The player's morale, in morale points.</param>
public readonly record struct Wellbeing(bool FoodGone, bool WaterGone, double Morale)
{
    /// <summary>The wellbeing of the player on <paramref name="day"/>: a store is gone when it reads 0.</summary>
    public static Wellbeing On(StationDay day) =>
        new(day.Stored.FoodKcal <= 0, day.Stored.WaterLitres <= 0, day.Morale);

    /// <summary>How many more seconds of tiredness a second awake adds, on top of the hard-work extra.</summary>
    public double ExtraRate(WellbeingTunables tunables) =>
        (FoodGone ? tunables.NoFoodExtra : 0) + (WaterGone ? tunables.NoWaterExtra : 0);

    /// <summary>
    /// How many seconds later every tiredness level starts, or sooner when it is below 0: a share of the morale, up to
    /// a limit either way.
    /// </summary>
    public double LevelShift(WellbeingTunables tunables) =>
        Math.Clamp(Morale * tunables.MoraleSecondsPerPoint, -tunables.MoraleMaxSeconds, tunables.MoraleMaxSeconds);
}

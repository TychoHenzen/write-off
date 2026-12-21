namespace WriteOff.Core.Survival;

/// <summary>What one day at the station left behind.</summary>
/// <param name="Supplies">The supplies left in store at the end of the day.</param>
/// <param name="MoraleGain">
/// How much the day's food raised morale, in morale points. It is below 0 when the food lowered it.
/// </param>
public readonly record struct DayUpkeep(Supplies Supplies, double MoraleGain);

namespace WriteOff.Core.Survival;

/// <summary>What one day at the station left behind.</summary>
/// <param name="Supplies">The supplies left in store at the end of the day.</param>
/// <param name="MoraleGain">How much the day's food raised morale, in morale points.</param>
/// <param name="FoodCost">What the day's food cost, in credits.</param>
public readonly record struct DayUpkeep(Supplies Supplies, double MoraleGain, double FoodCost);

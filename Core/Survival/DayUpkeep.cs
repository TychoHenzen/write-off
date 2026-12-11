namespace WriteOff.Core.Survival;

/// <summary>What one day at the station left behind.</summary>
/// <param name="Supplies">The supplies left in store at the end of the day.</param>
public readonly record struct DayUpkeep(Supplies Supplies);

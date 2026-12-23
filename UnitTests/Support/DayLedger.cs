namespace WriteOff.UnitTests.Support;

/// <summary>One day of <see cref="NinetyDays"/>: the credits taken in and spent on needs, the modules.</summary>
internal readonly record struct DayLedger(int Day, double Income, double Upkeep, int Modules);

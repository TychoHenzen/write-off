namespace WriteOff.Core.Scanning;

/// <summary>What a close pass reads of how many hazards of one kind a wreck holds, such as its fuel tanks.</summary>
public readonly record struct HazardReading(string Name, Estimate Count);

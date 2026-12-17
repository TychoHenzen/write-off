namespace WriteOff.Core.Field;
/// <summary>
/// What holding the strip control for a moment did: the part it cut off, if any, what to say, and the id of the part
/// the cutter is on, or null when there is nothing it can cut.
/// </summary>
public readonly record struct StripStep(StripPart? Cut, string Notice, string? Working);

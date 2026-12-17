namespace WriteOff.Core.Field;
/// <summary>What holding the strip control for a moment did: the part it cut off, if any, and what to say.</summary>
public readonly record struct StripStep(StripPart? Cut, string Notice);

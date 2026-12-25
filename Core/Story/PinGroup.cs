namespace WriteOff.Core.Story;

/// <summary>The pins found on one ship, in the order they were found.</summary>
public sealed record PinGroup(PinShip Ship, IReadOnlyList<Pin> Pins);

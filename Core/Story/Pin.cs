namespace WriteOff.Core.Story;

/// <summary>One found item on the board: the ship it came from, and the words or picture caption it showed.</summary>
public sealed record Pin(PinId Id, PinShip Ship, string Words);

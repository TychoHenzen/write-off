using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A pin and its card's middle, in metres from the cork's middle, x to the right and y up.</summary>
public readonly record struct PlacedPin(Pin Pin, Vector2 At);

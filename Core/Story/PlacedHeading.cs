using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A ship's name over its column: where its middle is, in metres from the cork's middle.</summary>
public readonly record struct PlacedHeading(string Title, Vector2 At);

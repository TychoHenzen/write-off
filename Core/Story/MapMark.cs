using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A map target with stable identity, position and optional shuttle heading.</summary>
public readonly record struct MapMark(MapMarkKind Kind, string Label, string Id, Vector2 At, float HeadingRadians = 0);

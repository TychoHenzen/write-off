using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>One mark on the ring map.</summary>
/// <param name="Kind">What the mark stands for.</param>
/// <param name="Label">What the map writes beside it.</param>
/// <param name="At">Where it lies across the ring's plane, in metres from the ring's origin (x, then z).</param>
public readonly record struct MapMark(MapMarkKind Kind, string Label, Vector2 At);

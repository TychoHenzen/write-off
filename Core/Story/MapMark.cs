using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>One mark on the ring map.</summary>
/// <param name="Kind">What the mark stands for.</param>
/// <param name="Label">What the map writes beside it.</param>
/// <param name="Id">The stable identity of the target as markers move and reorder.</param>
/// <param name="At">Where it lies across the ring's plane, in metres from the ring's origin (x, then z).</param>
/// <param name="HeadingRadians">The shuttle's heading clockwise from map north, when it is a shuttle mark.</param>
public readonly record struct MapMark(MapMarkKind Kind, string Label, string Id, Vector2 At, float HeadingRadians = 0);

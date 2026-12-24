using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// One plate of the skin: its id, its corners counter-clockwise seen from outside, and the look the ship's art paints
/// it in, which is empty for plain hull metal.
/// </summary>
internal readonly record struct SkinSlab(string Id, IReadOnlyList<Vector3> Corners, string Look = "");

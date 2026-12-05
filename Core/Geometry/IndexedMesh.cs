using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// A triangle mesh: its points, in metres, and its triangles as three indices into them each. Seen from outside, each
/// triangle runs clockwise, which is the way Godot draws a front face.
/// </summary>
public sealed record IndexedMesh(IReadOnlyList<Vector3> Vertices, IReadOnlyList<int> Triangles);

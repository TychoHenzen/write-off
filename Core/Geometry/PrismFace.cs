using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// One flat face of a prism. <see cref="Loop"/> runs counter-clockwise seen from outside, so it turns right-handed
/// around the outward <see cref="Normal"/>.
/// </summary>
public readonly record struct PrismFace(Vector3 Normal, IReadOnlyList<Vector3> Loop);

using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>
/// Where the grapple's ray met the ship this tick: the part, the point in the ship's frame, which is also the frame of
/// the body carrying the part wherever it drifts, and how far the point is from the suit's hand, in metres.
/// </summary>
public sealed record GrappleTarget(PartId Part, Vector3 Anchor, float Distance);

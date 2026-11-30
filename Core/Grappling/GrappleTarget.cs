using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>Where the grapple's ray met the ship this tick.</summary>
/// <param name="Part">The part it hit.</param>
/// <param name="Anchor">
/// The point it hit, in the ship's frame. That is also the frame of the body carrying the part, wherever it drifts.
/// </param>
/// <param name="Distance">How far the point is from the suit's hand, in metres.</param>
public sealed record GrappleTarget(PartId Part, Vector3 Anchor, float Distance);

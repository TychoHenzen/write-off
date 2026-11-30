using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// Where the crosshair lands on the ship: the part it hits, and the point, in metres in the ship's frame.
/// </summary>
public sealed record Aim(PartId Part, Vector3 Point);

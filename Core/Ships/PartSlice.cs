using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>A slice through one part along a plane, in metres in the ship's frame.</summary>
public readonly record struct PartSlice(PartId Part, Plane Plane);

using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>Words a part carries, such as a room's name. <c>At</c> is in metres in the ship's frame.</summary>
public sealed record PartSign(string Text, Vector3 At, SignFacing Facing);

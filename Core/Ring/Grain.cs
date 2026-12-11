using System.Numerics;

namespace WriteOff.Core.Ring;

/// <summary>
/// One grain of rock or ice in the ring: where its middle sits, in metres from the ring's origin, its full size along
/// each of its own axes, in metres, and how it is turned.
/// </summary>
public readonly record struct Grain(Vector3 Position, Vector3 Size, Quaternion Turn, GrainKind Kind);

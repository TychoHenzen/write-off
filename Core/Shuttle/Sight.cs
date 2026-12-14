using System.Numerics;

namespace WriteOff.Core.Shuttle;

/// <summary>Where the shuttle's scanner looks from, and the way it faces, as a unit vector.</summary>
public readonly record struct Sight(Vector3 From, Vector3 Forward);

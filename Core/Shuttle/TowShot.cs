using System.Numerics;

namespace WriteOff.Core.Shuttle;

/// <summary>The wreck's spin after a pulsed shot, in rad/s about each axis, and what the cockpit says.</summary>
public sealed record TowShot(Vector3 Spin, string Notice);

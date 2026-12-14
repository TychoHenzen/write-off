using System.Numerics;

namespace WriteOff.Core.Shuttle;

/// <summary>
/// Where the shuttle flies in to for a close pass, or none when the wreck is too far off, with what the cockpit says.
/// </summary>
public readonly record struct PassApproach(Vector3? PassPoint, string Notice);

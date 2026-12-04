using WriteOff.Core.Geometry;

namespace WriteOff.Core.Bay;

/// <summary>
/// Where the tractor beams work, in metres in the bay's frame: the clamp point they hold, the wreck's bounds as it
/// docked, and the height of the floor the emitters stand on.
/// </summary>
public readonly record struct BeamSite(Box Clamp, Box Wreck, float Floor);

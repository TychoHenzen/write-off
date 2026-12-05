using WriteOff.Core.Geometry;

namespace WriteOff.Core.Bay;

/// <summary>
/// Where the tractor beams work, in metres in the bay's frame: the clamp point they hold, and the wreck's bounds as it
/// docked.
/// </summary>
public readonly record struct BeamSite(Box Clamp, Box Wreck);

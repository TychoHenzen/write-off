using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Shuttle;

/// <summary>One part of a wreck in tow: the space it fills in the wreck's frame and what it is worth.</summary>
/// <param name="Id">The part's name in the wreck.</param>
/// <param name="Space">The part's box, in metres in the wreck's frame.</param>
/// <param name="Worth">What the part's materials are worth, in credits.</param>
public readonly record struct WreckPart(PartId Id, Box Space, double Worth);

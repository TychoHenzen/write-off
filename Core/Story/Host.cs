using WriteOff.Core.Generation;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>A wreck of the story: where it lies, the ship it is and the fragments it holds.</summary>
/// <param name="Spot">Where the wreck lies in the ring and the seed its ship is built from.</param>
/// <param name="Ship">The ship the generator builds from the spot's seed, which the fragments fit.</param>
/// <param name="Held">The fragments the ship holds.</param>
/// <param name="Anchor">The id of the anchor wreck this is, or null for a wreck the world scattered.</param>
public sealed record Host(WreckSpot Spot, GeneratedShip Ship, IReadOnlyList<Fragment> Held, string? Anchor = null);

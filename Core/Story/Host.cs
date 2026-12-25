using WriteOff.Core.Generation;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>A wreck of the story: where it lies, its ship, the fragments it holds and its anchor id, if any.</summary>
public sealed record Host(WreckSpot Spot, GeneratedShip Ship, IReadOnlyList<Fragment> Held, string? Anchor = null);

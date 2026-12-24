using WriteOff.Core.Ships;

namespace WriteOff.Core.Power;

/// <summary>A player's try at plugging a power cell into a ship computer.</summary>
/// <param name="Computer">The part the player pressed use on.</param>
/// <param name="Cell">The battery bank nearest to it, or null when none lies loose in the bay.</param>
/// <param name="Distance">How far the cell is from the computer, in metres. Ignored without a cell.</param>
public readonly record struct PlugAttempt(PartId Computer, PartId? Cell, float Distance);

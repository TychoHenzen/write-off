using WriteOff.Core.Ships;

namespace WriteOff.Core.Power;

/// <summary>What a try at plugging a power cell in came to: the change it made, if any, and a notice.</summary>
/// <param name="Change">The ship after the cell was plugged in, or null when nothing was.</param>
/// <param name="Notice">What to tell the player, or empty when the part pressed on is no computer.</param>
public readonly record struct PlugResult(Plugged? Change, string Notice);

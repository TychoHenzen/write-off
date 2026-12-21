using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>
/// What happened between the last day and this dawn: how the player came to wake, and whether the dump tug left a
/// fresh hauler in the ring.
/// </summary>
public readonly record struct Overnight(Waking Waking, bool FreshHauler);

namespace WriteOff.Core.Generation;

/// <summary>
/// A module clamped beside the spine, such as a cargo pod. <c>Host</c> is the position in
/// <see cref="GeneratedShip.Modules"/> of the module it hangs beside, and <c>Side</c> is -1 to port and 1 to
/// starboard.
/// </summary>
public sealed record SideModule(ModuleKind Kind, int Host, int Side);

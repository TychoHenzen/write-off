using WriteOff.Core.Sorting;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs that set crew remains up, so a capture or a smoke check need not hunt for them. They have no key
/// and no line in the controls file, and only a debug build adds them.
/// </summary>
public static class RemainsDevKeys
{
    /// <summary>
    /// Adds the keys <c>dev_dock_remains_hauler</c>, which docks the first hauler that carries crew remains,
    /// <c>dev_remains_to_chute</c> and <c>dev_remains_to_recovery_bay</c>, which cut the first remains free and lay
    /// them there, and <c>dev_remains_struck</c>, which gives them a hard knock.
    /// </summary>
    public static void AddTo(StationStores stores)
    {
        var remains = new DevRemains(stores.Bay);
        DevKey.AddTo(stores, "dev_dock_remains_hauler", remains.Dock);
        DevKey.AddTo(stores, "dev_remains_to_chute", () => remains.Lay(DropKind.MixedChute));
        DevKey.AddTo(stores, "dev_remains_to_recovery_bay", () => remains.Lay(DropKind.RecoveryBay));
        DevKey.AddTo(stores, "dev_remains_struck", remains.Strike);
    }
}

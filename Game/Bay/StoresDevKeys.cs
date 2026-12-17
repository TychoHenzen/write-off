using WriteOff.Core.Survival;
namespace WriteOff.Game.Bay;
/// <summary>
/// The debug inputs the stores add in a debug build: the capture tool's "press" list and the smoke checks send them.
/// They have no key and no line in the controls file.
/// </summary>
public static class StoresDevKeys
{
    /// <summary>
    /// Adds the keys <c>dev_suit_air_low</c>, <c>dev_stores_20_days</c>, <c>dev_sort_stock</c> and
    /// <c>dev_dock_worn_hauler</c>.
    /// </summary>
    public static void AddTo(StationStores stores, SuitAir suitAir, DistressCall distress)
    {
        DevKey.AddTo(stores, "dev_suit_air_low", () => suitAir.DropToLow(stores.Today.Stored));
        DevKey.AddTo(stores, "dev_stores_20_days", () => stores.Track(distress.WithoutAir(stores.Today)));
        DevKey.AddTo(stores, "dev_sort_stock", new DevStock(stores.Bay).Sort);
        DevKey.AddTo(stores, "dev_dock_worn_hauler", new DevHauler(stores.Bay).Dock);
    }
}

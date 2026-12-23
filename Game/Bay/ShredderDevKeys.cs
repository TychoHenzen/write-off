using System.Linq;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs that set the shredder up, so a capture or a smoke check need not play to the Tender's call. They
/// have no key and no line in the controls file, and only a debug build adds them.
/// </summary>
public static class ShredderDevKeys
{
    /// <summary>
    /// Adds the keys <c>dev_shredder_built</c>, which builds the shredder without a call or a price and switches it on,
    /// <c>dev_shredder_switch</c>, which switches it on or off, and <c>dev_hopper_scrap</c>, which tips plates of the
    /// wreck into its hopper.
    /// </summary>
    public static void AddTo(StationStores stores)
    {
        DevKey.AddTo(stores, "dev_shredder_built", () => stores.Track(Built(stores.Today)));
        DevKey.AddTo(stores, "dev_shredder_switch", () => stores.Track(Switched(stores.Today)));
        DevKey.AddTo(stores, "dev_hopper_scrap", new DevHopper(stores.Bay).Fill);
    }

    private static StationDay Switched(StationDay today) => today with { ShredderOn = !today.ShredderOn };

    private static StationDay Built(StationDay today) =>
        today.Modules.Contains(ShredderTunables.Id)
            ? today
            : today with { Modules = [.. today.Modules, ShredderTunables.Id], ShredderOn = true };
}

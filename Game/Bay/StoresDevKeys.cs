using Godot;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs the stores add in a debug build: the capture tool's "press" list and the smoke checks send them.
/// They have no key and no line in the controls file. <c>dev_hold_use_tool</c> and <c>dev_release_use_tool</c> keep
/// the use-tool action down between shots, which a capture shot's "hold" cannot, so a later shot can tap
/// <c>reel_in</c> or <c>throw_piece</c> while the grapple holds a piece.
/// </summary>
public static class StoresDevKeys
{
    internal static void Register(StationStores stores, SuitAir air, StationRescue rescue)
    {
        if (OS.IsDebugBuild())
        {
            AddTo(stores, air, rescue);
            ShredderDevKeys.AddTo(stores);
            RemainsDevKeys.AddTo(stores);
        }
    }

    /// <summary>
    /// Adds the keys <c>dev_suit_air_low</c>, <c>dev_stores_20_days</c>, <c>dev_sort_stock</c>,
    /// <c>dev_dock_worn_hauler</c>, <c>dev_set_off_cuts</c>, <c>dev_hold_use_tool</c> and <c>dev_release_use_tool</c>.
    /// </summary>
    public static void AddTo(StationStores stores, SuitAir suitAir, StationRescue rescue)
    {
        DevKey.AddTo(stores, "dev_suit_air_low", () => suitAir.DropToLow(stores.Today.Stored));
        DevKey.AddTo(stores, "dev_stores_20_days", () => stores.Track(rescue.Distress().WithoutAir(stores.Today)));
        DevKey.AddTo(stores, "dev_sort_stock", new DevStock(stores.Bay).Sort);
        DevKey.AddTo(stores, "dev_dock_worn_hauler", new DevHauler(stores.Bay).Dock);
        DevKey.AddTo(stores, "dev_set_off_cuts", new DevCuts(stores.Bay.Ship).SetOff);
        DevKey.AddTo(stores, "dev_hold_use_tool", () => Input.ActionPress(ToolControls.UseTool));
        DevKey.AddTo(stores, "dev_release_use_tool", () => Input.ActionRelease(ToolControls.UseTool));
        HealthDevKeys.AddTo(stores);
        WellbeingDevKeys.AddTo(stores);
    }
}

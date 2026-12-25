using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

/// <summary>
/// The Tender's rescue of the station's stores. The distress call is counted in what a day uses with the built modules
/// running, so the rescue's floor of each store is the same runway the night screen shows.
/// </summary>
public sealed class StationRescue(StationStores stores, DistressTunables tunables, HealthTunables health)
{
    /// <summary>The distress call for the day the player is on.</summary>
    public DistressCall Distress() => new(stores.Catalogue.Use(stores.Today), tunables, health);

    /// <summary>
    /// The suit air is gone: the notice says why, the jaws let go of the wreck, and the suit air is refilled. Returns
    /// the day the rescue leaves the station on.
    /// </summary>
    public StationDay Carry()
    {
        var today = stores.Today;
        var distress = Distress();
        var jaws = stores.Bay.Berth.Holding ? JawsState.Full : JawsState.Empty;
        stores.Hud.ShowRescue(distress.Notice(today, jaws), distress.NoticeSeconds);
        stores.Bay.Berth.Clear();
        stores.SuitAir.Refill();
        return distress.Rescue(today);
    }
}

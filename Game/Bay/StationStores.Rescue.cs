using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

// The rescue half of the station stores, split out to keep each file short.
public partial class StationStores
{
    /// <summary>
    /// The distress call for the day the player is on, counted in what a day uses with the built modules running, so
    /// the rescue's floor of each store is the same runway the night screen shows.
    /// </summary>
    public DistressCall Distress() => new(Catalogue.Use(_today), _distressTunables);

    // The suit air is gone: the notice says why, the jaws let go of the wreck, and the next morning starts rested.
    private void Rescue()
    {
        var distress = Distress();
        var jaws = Bay.Berth.Holding ? JawsState.Full : JawsState.Empty;
        Hud.ShowRescue(distress.Notice(_today, jaws), distress.NoticeSeconds);
        Bay.Berth.Clear();
        _suitAir.Refill();
        Track(distress.Rescue(_today));
        Tired.SetAwakeSeconds(0);
        Woke?.Invoke(Waking.Rescued);
    }
}

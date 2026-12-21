using Godot;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The station's food, water, oxygen, fuel, credits and stock as the days pass. The HUD's supplies panel shows where
/// the day stands. A day slept is a night passed, so the player wakes rested. Once the station's oxygen is gone, the
/// suit air runs down, and when it is gone the Tender's rescue empties the jaws.
/// </summary>
public partial class StationStores : Node
{
    private StationDay _today = null!;
    private DistressCall _distress = null!;
    private SuitAir _suitAir = null!;
    private SuppliesPanel _panel = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    /// <summary>The bay whose jaws the rescue empties.</summary>
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    /// <summary>The day the player is on, with what the station holds.</summary>
    public StationDay Today => _today;

    /// <summary>The Tender's catalogue of modules, which says what a day uses with the built ones running.</summary>
    public Catalogue Catalogue { get; private set; } = null!;

    /// <summary>The air in the player's suit tanks, which a save keeps.</summary>
    public SuitAir SuitAir => _suitAir;

    /// <summary>Raised when the player wakes to a new day: after a night's sleep, or after a rescue.</summary>
    public event System.Action<Waking>? Woke;

    public override void _Ready()
    {
        var tunables = DataFiles.Load<SurvivalTunables>("survival.json");
        var distressTunables = DataFiles.Load<DistressTunables>("distress.json");
        _distress = new DistressCall(tunables, distressTunables);
        _suitAir = new SuitAir(distressTunables);
        var tender = new Tender(DataFiles.Load<TradeTunables>("trade.json"));
        Catalogue = new Catalogue(DataFiles.Load<ModuleTunables>("modules.json"), tender, tunables);
        _panel = new SuppliesPanel(Hud, Catalogue.Use, _suitAir);
        if (OS.IsDebugBuild())
        {
            StoresDevKeys.AddTo(this, _suitAir, _distress);
        }
        Track(tender.Opening(new Upkeep(tunables).FirstDay()));
    }

    public override void _PhysicsProcess(double delta)
    {
        _suitAir.Breathe(_today.Stored, delta);
        if (_suitAir.Gone)
        {
            Rescue();
        }
        // The suit air falls with every frame of play, so the panel's line for it must follow.
        _panel.Show(_today);
    }

    /// <summary>Shows <paramref name="today"/> as the day the player is on.</summary>
    public void Track(StationDay today)
    {
        _today = today;
        Bay.Drops.Stored = today.Stock;
        _panel.Show(today);
    }

    /// <summary>The day ends and a night passes: the player eats, drinks and breathes, and wakes rested.</summary>
    public void Sleep()
    {
        Track(new Upkeep(Catalogue.Use(_today)).EndDay(_today));
        Tired.SetAwakeSeconds(0);
        Woke?.Invoke(Waking.Slept);
    }

    // The suit air is gone: the notice says why, the jaws let go of the wreck, and the next morning starts rested.
    private void Rescue()
    {
        var jaws = Bay.Berth.Holding ? JawsState.Full : JawsState.Empty;
        Hud.ShowRescue(_distress.Notice(_today, jaws), _distress.NoticeSeconds);
        Bay.Berth.Clear();
        _suitAir.Refill();
        Track(_distress.Rescue(_today));
        Tired.SetAwakeSeconds(0);
        Woke?.Invoke(Waking.Rescued);
    }
}

using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The station's food, water and oxygen as the days pass. The player's keys switch the diet and end the day, and the
/// HUD's supplies panel shows where the day stands. A day ended is a night slept, so the player wakes rested. Once the
/// station's oxygen is gone, the suit air runs down, and when it is gone the Tender's rescue empties the jaws.
/// </summary>
public partial class StationStores : Node
{
    private Upkeep _upkeep = null!;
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

    public override void _Ready()
    {
        var tunables = DataFiles.Load<SurvivalTunables>("survival.json");
        var distressTunables = DataFiles.Load<DistressTunables>("distress.json");
        _upkeep = new Upkeep(tunables);
        _distress = new DistressCall(tunables, distressTunables);
        _suitAir = new SuitAir(distressTunables);
        _panel = new SuppliesPanel(Hud, tunables, _suitAir);
        if (OS.IsDebugBuild())
        {
            // No key and no line in the controls file: the capture tool's "press" list and the smoke checks send them.
            DevKey.AddTo(this, "dev_suit_air_low", () => _suitAir.DropToLow(_today.Stored));
            DevKey.AddTo(this, "dev_stores_20_days", () => Track(_distress.WithoutAir(_today)));
            DevKey.AddTo(this, "dev_sort_stock", new DevStock(Bay).Sort);
        }

        Track(_upkeep.FirstDay());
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

    public override void _UnhandledInput(InputEvent @event)
    {
        // Every day or diet change a key makes must show on the panel, and the panel hides while the player is aboard.
        if (!Hud.Supplies.IsVisibleInTree())
        {
            return;
        }

        if (@event.IsActionPressed(UiActions.SwitchDiet))
        {
            Track(_today.WithOtherDiet());
        }

        if (@event.IsActionPressed(UiActions.EndDay))
        {
            Track(_upkeep.EndDay(_today));
            Tired.SetAwakeSeconds(0);
        }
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
    }

    private void Track(StationDay today)
    {
        _today = today;
        _panel.Show(today);
    }
}

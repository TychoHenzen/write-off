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
    private SurvivalTunables _tunables = null!;
    private Upkeep _upkeep = null!;
    private StationDay _today = null!;
    private DistressTunables _distressTunables = null!;
    private DistressCall _distress = null!;
    private double _suitAirSeconds;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    /// <summary>The bay whose jaws the rescue empties.</summary>
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<SurvivalTunables>("survival.json");
        _upkeep = new Upkeep(_tunables);
        _distressTunables = DataFiles.Load<DistressTunables>("distress.json");
        _distress = new DistressCall(_tunables, _distressTunables);
        Track(_upkeep.FirstDay());
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_today.Stored.OxygenKg > 0)
        {
            return;
        }

        _suitAirSeconds += delta;
        if (_suitAirSeconds >= _distressTunables.SuitAirSeconds)
        {
            Rescue();
        }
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

    // The suit air is gone: the Tender takes the player in, the jaws let go of the wreck, and the next morning starts.
    private void Rescue()
    {
        Bay.Berth.Clear();
        _suitAirSeconds = 0;
        Track(_distress.Rescue(_today));
    }

    private void Track(StationDay today)
    {
        _today = today;
        Hud.ShowSupplies(SupplyReadout.Of(today, _tunables));
    }
}

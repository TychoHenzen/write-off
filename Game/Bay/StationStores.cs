using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The station's food, water and oxygen as the days pass. The player's keys switch the diet and end the day, and the
/// HUD's supplies panel shows where the day stands. A day ended is a night slept, so the player wakes rested. Once the
/// station's oxygen is gone, the suit air runs down, and when it is gone the Tender's rescue empties the jaws. The debug
/// build's input action <c>dev_suit_air_low</c> drops the suit air at once to its last minutes, so a capture or a
/// smoke check reaches the rescue without waiting. It has no key, and <c>Data/controls.json</c> leaves it out, so the
/// help never lists it. A release export never has the action.
/// </summary>
public partial class StationStores : Node
{
    private const string SuitAirLow = "dev_suit_air_low";

    private SurvivalTunables _tunables = null!;
    private Upkeep _upkeep = null!;
    private StationDay _today = null!;
    private DistressCall _distress = null!;
    private SuitAir _suitAir = null!;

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
        var distressTunables = DataFiles.Load<DistressTunables>("distress.json");
        _distress = new DistressCall(_tunables, distressTunables);
        _suitAir = new SuitAir(distressTunables);
        if (OS.IsDebugBuild() && !InputMap.HasAction(SuitAirLow))
        {
            InputMap.AddAction(SuitAirLow);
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
        ShowPanel();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (OS.IsDebugBuild() && @event.IsActionPressed(SuitAirLow))
        {
            _suitAir.DropToLow(_today.Stored);
        }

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
        _suitAir.Refill();
        Track(_distress.Rescue(_today));
    }

    private void Track(StationDay today)
    {
        _today = today;
        ShowPanel();
    }

    // The day's lines, and below them the suit air left while the player lives on it.
    private void ShowPanel()
    {
        var panel = SupplyReadout.Of(_today, _tunables);
        Hud.ShowSupplies(SuitAir.InUse(_today.Stored) ? $"{panel}\n{_suitAir.Readout}" : panel);
    }
}

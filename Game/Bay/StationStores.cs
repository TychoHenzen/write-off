using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The station's food, water and oxygen as the days pass. The player's keys switch the diet and end the day, and the
/// HUD's supplies panel shows where the day stands. A day ended is a night slept, so the player wakes rested.
/// </summary>
public partial class StationStores : Node
{
    private SurvivalTunables _tunables = null!;
    private Upkeep _upkeep = null!;
    private StationDay _today = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<SurvivalTunables>("survival.json");
        _upkeep = new Upkeep(_tunables);
        Track(_upkeep.FirstDay());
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

    private void Track(StationDay today)
    {
        _today = today;
        Hud.ShowSupplies(SupplyReadout.Of(today, _tunables));
    }
}

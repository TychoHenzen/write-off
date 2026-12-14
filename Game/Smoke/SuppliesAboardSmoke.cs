using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the diet and end of day keys do nothing while the player is aboard the shuttle. The supplies
/// panel is hidden there, so a day or diet change made by a key would show nowhere until the player left the shuttle.
/// </summary>
public partial class SuppliesAboardSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        var supplies = Bay.Hud.Supplies;
        var kept = supplies.Text;

        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Boarded, "the shuttle after the board key");
        SmokeChecks.ExpectEqual(supplies.IsVisibleInTree(), false, "whether the panel shows in the cockpit");
        await SmokeChecks.Tap(tree, UiActions.SwitchDiet);
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(supplies.Text, kept, "the panel after the diet and end of day keys aboard");

        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(supplies.IsVisibleInTree(), true, "whether the panel is back outside");
        SmokeChecks.ExpectEqual(supplies.Text, kept, "the panel once outside again");
        SmokeChecks.Pass(this);
    }
}

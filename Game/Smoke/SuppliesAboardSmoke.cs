using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the end of day key does nothing while the player is aboard the shuttle. The supplies panel is
/// hidden there, so a day ended by a key would show nowhere until the player left the shuttle.
/// </summary>
public partial class SuppliesAboardSmoke : Node
{
    private const double RescueSpeed = 30;
    private const int RescueFrames = 24;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public PageScreen Page { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        var supplies = Bay.Hud.Supplies;
        var day = Bay.Stores.Today.Number;
        SmokeChecks.ExpectEqual(supplies.Visible, false, "station details hidden at spawn");
        await ExpectStationStatus(tree);

        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, true, "the night page outside the shuttle");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day, "the day before sleeping");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, true, "the dawn page after sleeping outside");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day + 1, "the day after sleeping outside");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, false, "the dawn page after closing it");
        var rescueDay = await AboardRescue(tree, day);

        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(supplies.Visible, false, "station status is hidden after disembarking");
        await ExpectStationStatus(tree);
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, true, "day controls after disembarking");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, rescueDay, "the day before the next sleep");
        SmokeChecks.Pass(this);
    }

    private async System.Threading.Tasks.Task<int> AboardRescue(SceneTree tree, int day)
    {
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Boarded, "the shuttle after the board key");
        await SmokeChecks.Tap(tree, UiActions.ToggleStationStatus);
        SmokeChecks.ExpectEqual(Bay.Hud.Supplies.IsVisibleInTree(), false, "whether station status opens aboard");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, false, "whether day controls open a page aboard");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day + 1, "the day after the end-day key aboard");
        await SmokeChecks.Tap(tree, "dev_stores_20_days");
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
        await StationChecks.PlayFast(tree, RescueSpeed, RescueFrames);
        SmokeChecks.ExpectEqual(Page.IsOpen, true, "the rescue page aboard");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day + 2, "the day after rescue aboard");
        var rescueDay = Bay.Stores.Today.Number;
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, false, "the rescue page after closing it aboard");

        return rescueDay;
    }

    private async System.Threading.Tasks.Task ExpectStationStatus(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.ToggleStationStatus);
        SmokeChecks.ExpectEqual(Bay.Hud.Supplies.Visible, true, "station status opens on demand");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "station status owns input");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(Page.IsOpen, false, "station status cannot open the day page behind it");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Bay.Hud.Supplies.Visible, false, "Escape hides station status");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "station status returns gameplay input");
    }
}

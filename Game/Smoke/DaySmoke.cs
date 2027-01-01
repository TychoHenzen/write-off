using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the day from dawn to night. The end-day key opens the night screen with the days of runway as
/// a headline of its own, and the day has not ended yet. The key again sleeps: the next day dawns with its price
/// board up, and the player has eaten that day. A wreck still in the jaws is there at dawn, and the player goes
/// straight back to cutting it.
/// </summary>
public partial class DaySmoke : Node
{
    // Half a second for the fields to draw each piece in and the signs to read it.
    private const int SettleFrames = 30;

    // How far the food eaten may be from the exact figure, in kcal.
    private const float Rounding = 0.01f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        var wreck = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        var before = Bay.Stores.Today.Stored.FoodKcal;
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether a page is up at the start of the day");

        await NightAndDawn(tree, page);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, 2, "the day after sleeping");
        var dawn = page.Text;
        var priced = dawn.StartsWith("Dawn, day 2", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(priced, true, $"the dawn's price board {dawn}");
        PageChecks.ExpectNoHeadline(page, "the dawn's page");
        var eaten = before - Bay.Stores.Today.Stored.FoodKcal;
        var daily = DataFiles.Load<SurvivalTunables>("survival.json").DailyFoodKcal;
        SmokeChecks.ExpectBelow((float)Math.Abs(eaten - daily), Rounding, "how far the food eaten is from a day's");

        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether the dawn's page is put away by the end-day key");
        await ExpectCuttingGoesOn(tree, wreck);
        SmokeChecks.Pass(this);
    }

    private async Task NightAndDawn(SceneTree tree, PageScreen page)
    {
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether the night screen is up after the end-day key");
        PageChecks.ExpectHeadline(page);
        SmokeChecks.ExpectEqual(page.Body.Visible, false, "whether night needs use their visual cards");
        var cards = page.Cards.GetChildren().OfType<PanelContainer>().ToList();
        SmokeChecks.ExpectEqual(cards.Count, 8, "the station summary and seven night need cards");
        var headings = cards.Select(card => ((VBoxContainer)card.GetChild(0)).GetChild<Label>(0).Text).ToArray();
        SmokeChecks.ExpectEqual(headings.SequenceEqual(
            ["Station", "Food", "Water", "Oxygen", "Power", "Shuttle fuel", "Suit and tool stock", "Medical"]),
            true,
            $"the rendered night card headings {headings}");
        PageChecks.ExpectFits(page);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, 1, "the day while the night screen is up");
        var supplies = page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Supplies (Tender away)");
        SmokeChecks.ExpectEqual(supplies.Disabled, true, "whether unavailable supplies are disabled at night");
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether a disabled supplies action leaves the night page open");
        SmokeChecks.ExpectEqual(page.Cards.GetChildCount(), 8, "whether the night needs remain open after that action");
        await CancelNight(tree, page);
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Sleep until dawn"));
    }

    private async Task CancelNight(SceneTree tree, PageScreen page)
    {
        var night = Bay.Stores.Today;
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cancel"));
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether cancelling the night view closes it");
        SmokeChecks.ExpectEqual(Bay.Stores.Today, night, "the day after cancelling sleep");
    }

    // The wreck held at bedtime is held at dawn, and a cut of it still lands in the bins and on the rack.
    private async Task ExpectCuttingGoesOn(SceneTree tree, Node wreck)
    {
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, true, "whether the jaws still hold the wreck at dawn");
        SmokeChecks.ExpectEqual(IsInstanceValid(wreck), true, "whether the wreck's body is still in the bay");
        await SmokeChecks.Tap(tree, "dev_sort_stock");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectAbove(Bay.Drops.Caught().Count(), 0, "the pieces cut from the wreck at dawn");
    }
}

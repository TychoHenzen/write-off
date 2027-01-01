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
        await SmokeChecks.Tap(tree, "dev_sort_stock");

        await NightAndDawn(tree, page);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, 2, "the day after sleeping");
        var dawn = page.Headline.Text;
        var hab = dawn.StartsWith("Dawn, day 2", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(hab, true, $"the dawn's hab view {dawn}");
        SmokeChecks.ExpectEqual(page.Cards.GetChildren().OfType<PanelContainer>().Count() >= 7, true,
            "whether the dawn view shows the station needs and stock");
        SmokeChecks.ExpectEqual(page.Text.Contains("Tender next calls"), true,
            $"the dawn's Tender status {page.Text}");
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Used "), true, $"the dawn's sleep consequences {page.Notice.Text}");
        SmokeChecks.ExpectAbove((float)Bay.Player.Tired.Tiredness.State.TiredSeconds, 0,
            "the tiredness after choosing a short night");
        var eaten = before - Bay.Stores.Today.Stored.FoodKcal;
        var daily = DataFiles.Load<SurvivalTunables>("survival.json").DailyFoodKcal;
        SmokeChecks.ExpectBelow((float)Math.Abs(eaten - daily), Rounding, "how far the food eaten is from a day's");

        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether the dawn's page is put away by the end-day key");
        await DaySmokeChecks.ExpectCuttingGoesOn(Bay, tree, wreck);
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
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cook next meal"));
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Meal planned:"), true,
            $"the cooked meal result {page.Notice.Text}");
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Review finds"));
        SmokeChecks.ExpectEqual(page.Headline.Text, "Today's finds", "the day-find review page");
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Close"));
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether a disabled supplies action leaves the night page open");
        SmokeChecks.ExpectEqual(page.Cards.GetChildCount(), 8, "whether the night needs remain open after that action");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "whether the night page owns gameplay input");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = true });
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection.Tool.ToString(), "Driver",
            "whether a gameplay tool selection leaks behind the night page");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = false });
        await CancelNight(tree, page);
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        var day = Bay.Stores.Today.Number;
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether Escape closes the night view");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day, "whether Escape leaves the day unchanged");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Sleep 4 hours"));
    }

    private async Task CancelNight(SceneTree tree, PageScreen page)
    {
        var night = Bay.Stores.Today;
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cancel"));
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether cancelling the night view closes it");
        SmokeChecks.ExpectEqual(Bay.Stores.Today, night, "the day after cancelling sleep");
    }

}

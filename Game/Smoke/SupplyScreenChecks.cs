using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

public sealed class SupplyScreenChecks(BreakingBay bay, PageScreen page)
{
    private static readonly string[] Needs =
        ["Food", "Water", "Oxygen", "Power", "Shuttle fuel", "Suit and tool stock", "Medical"];

    public void ExpectSevenNeeds()
    {
        var lines = page.Text.Split('\n');
        foreach (var need in Needs)
        {
            var at = Array.FindIndex(lines, line => line.StartsWith(need + ":", StringComparison.Ordinal));
            ExpectEqual(at >= 0, true, $"whether the screen lists {need}");
            var options = lines[at + 1].Split(" cr").Length - 1;
            ExpectAbove(options, 1, $"the priced options of {need}");
        }

        ExpectEqual(page.Body.Visible, false, "whether supplies use structured cards instead of the text body");
        var cards = page.Cards.GetChildren().OfType<PanelContainer>().ToList();
        ExpectEqual(cards.Count, Needs.Length, "the need cards");
        var headings = cards.Select(card => ((VBoxContainer)card.GetChild(0)).GetChild<Label>(0).Text).ToArray();
        ExpectEqual(headings.SequenceEqual(Needs), true, $"the rendered need card headings {headings}");
        ExpectEqual(cards.Count(card => card.Modulate != Colors.White), 1, "the highlighted supply option");
        ExpectFits(page);
    }
    public static void ExpectFits(PageScreen page)
    {
        var window = page.GetViewport().GetVisibleRect();
        ExpectEqual(window.Encloses(page.GetGlobalRect()), true,
            $"whether page {page.GetGlobalRect()} is inside the window {window}");
        ExpectEqual(page.Body.GetLineCount(), page.Text.Split('\n').Length, $"the lines drawn of {page.Text}");
        foreach (var card in page.Cards.GetChildren().OfType<Control>())
        {
            ExpectEqual(window.Encloses(card.GetGlobalRect()), true,
                $"whether card {card.GetGlobalRect()} fits in {window}");
        }
    }
    public async Task SkipACall(SceneTree tree)
    {
        var before = bay.Stores.Today;
        await Tap(tree, UiActions.OpenSupplies);
        ExpectSevenNeeds();
        var position = bay.Player.GlobalPosition;
        var tool = bay.Player.Tools.Hand.Selection.Tool;
        await Tap(tree, "thrust_forward");
        await Tap(tree, "select_cutter");
        ExpectBelow((bay.Player.GlobalPosition - position).Length(), 0.001f,
            "whether movement reaches gameplay behind the supply page");
        ExpectEqual(bay.Player.Tools.Hand.Selection.Tool, tool, "whether tool selection reaches gameplay behind the supply page");
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cancel"));
        ExpectEqual(page.IsOpen, false, "whether the supply view closes from its mouse control");
        ExpectEqual(bay.Stores.Today, before, "the day after cancelling the supply view");
        await Tap(tree, UiActions.OpenSupplies);
        await CheckLayout(tree, new Vector2I(1280, 720));
        await CheckLayout(tree, new Vector2I(1920, 1080));
        await Tap(tree, UiActions.OpenSupplies);
        ExpectEqual(page.IsOpen, false, "whether the supply screen is put away");
        ExpectEqual(bay.Stores.Today, before, "the day after a skipped call");
    }
    private async Task CheckLayout(SceneTree tree, Vector2I size)
    {
        SmokeGui.SizeWindow(tree, size);
        await PhysicsFrames(tree, 2);
        ExpectEqual(page.GetGlobalRect().Size.X <= size.X, true, $"whether the page fits at {size}");
        var buttons = page.Actions.GetChildren().OfType<Button>().ToList();
        var window = page.GetViewport().GetVisibleRect();
        foreach (var button in buttons)
        {
            ExpectEqual(window.Encloses(button.GetGlobalRect()), true,
                $"whether {button.Text} at {button.GetGlobalRect()} fits in {window} at {size}");
            ExpectEqual(button.FocusMode, Control.FocusModeEnum.All, $"whether {button.Text} accepts keyboard focus");
        }
    }

    public async Task BuyWithoutCredits(SceneTree tree)
    {
        var before = bay.Stores.Today;
        bay.Stores.Track(before with { Credits = 0 });
        await Tap(tree, UiActions.OpenSupplies);
        await Tap(tree, UiActions.BuySupply);
        ExpectNews("and you hold 0 cr");
        ExpectEqual(bay.Stores.Today.Stored, before.Stored, "the stores after a purchase without credits");
        ExpectFits(page);
        await Tap(tree, UiActions.OpenSupplies);
        bay.Stores.Track(before);
    }

    private void ExpectNews(string words) => ExpectEqual(
        (page.Notice.Visible ? page.Notice.Text : string.Empty).Contains(words, StringComparison.Ordinal), true,
        $"whether '{page.Notice.Text}' says '{words}'");

    public async Task BuyBulkWater(SceneTree tree)
    {
        var before = bay.Stores.Today;
        await Tap(tree, UiActions.OpenSupplies);
        await ClickAction(tree, "Next need");
        await ClickAction(tree, "Next option");
        ExpectEqual(page.Text.Contains("[Bulk tank, 5 days:"), true, $"the marked option in {page.Text}");
        await ClickAction(tree, "Buy selected");
        var after = bay.Stores.Today;
        var litres = 5 * DataFiles.Load<SurvivalTunables>("survival.json").DailyWaterLitres;
        ExpectAbove((float)(after.Stored.WaterLitres - before.Stored.WaterLitres), (float)litres - 0.01f, "water");
        ExpectBelow((float)after.Credits, (float)before.Credits, "the credits after buying");
        ExpectEqual(after.Stored with { WaterLitres = before.Stored.WaterLitres }, before.Stored, "the other stores");
        ExpectNews("Bought Bulk tank (water)");
        ExpectFits(page);
        await Tap(tree, UiActions.OpenSupplies);
    }

    private Task ClickAction(SceneTree tree, string label) =>
        SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label));
}

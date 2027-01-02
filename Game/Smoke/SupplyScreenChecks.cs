using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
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
        var food = cards.Single(card => ((VBoxContainer)card.GetChild(0)).GetChild<Label>(0).Text == "Food");
        var foodLines = ((VBoxContainer)food.GetChild(0)).GetChild<Label>(1).Text.Split('\n');
        ExpectEqual(foodLines.Count(line => line.Contains("cr", StringComparison.Ordinal)) >= 4, true,
            "whether each food option has its own readable line alongside credits");
        PageChecks.ExpectFits(page);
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
        ExpectEqual(
            bay.Player.Tools.Hand.Selection.Tool,
            tool,
            "whether tool selection reaches gameplay behind the supply page");
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cancel"));
        ExpectEqual(page.IsOpen, false, "whether the mouse closes the supply view");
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

        await SmokeGui.Click(tree, buttons.Single(button => button.Text == "Next need"));
        ExpectSelectedNeed("Water", size);
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Previous need"));
        ExpectSelectedNeed("Food", size);
    }

    private void ExpectSelectedNeed(string expected, Vector2I size)
    {
        var card = page.Cards.GetChildren().OfType<PanelContainer>()
            .Single(panel => panel.Modulate != Colors.White);
        var heading = ((VBoxContainer)card.GetChild(0)).GetChild<Label>(0).Text;
        ExpectEqual(heading, expected, $"the mouse-selected need at {size}: {heading}");
    }

}

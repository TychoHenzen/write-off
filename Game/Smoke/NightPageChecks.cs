using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal static class NightPageChecks
{
    public static void ExpectFindCards(BreakingBay bay, PageScreen page)
    {
        var sorted = ReportStock.Of(bay.Drops.Reports);
        var cards = page.Cards.GetChildren().OfType<PanelContainer>().ToList();
        SmokeChecks.ExpectEqual(cards.Count, sorted.Count, "the actual sorted stock find cards");
        foreach (var lot in sorted)
        {
            var title = lot.Channel.Replace('_', ' ');
            var card = cards.Select(panel => (VBoxContainer)panel.GetChild(0))
                .Single(content => content.GetChild<Label>(0).Text == title);
            SmokeChecks.ExpectEqual(card.GetChild<Label>(1).Text.Contains($"{lot.Kilograms:#,0.#} kg"), true,
                $"the quantity in the {title} find card");
        }
    }

    public static async Task CheckKeyboardNavigation(SceneTree tree, PageScreen page)
    {
        var initial = FocusedButton(page);
        SmokeChecks.ExpectEqual(initial is null, false, "whether station keyboard focus starts on an action");
        await TapKey(tree, Key.Tab);
        var next = FocusedButton(page);
        SmokeChecks.ExpectEqual(next == initial, false, "whether Tab moves keyboard focus to another action");
        SmokeChecks.ExpectEqual(next?.Text, "Cook next meal", "whether Tab focuses the next night action");
        await TapKey(tree, Key.F6);
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Meal planned:"), true,
            $"whether keyboard activation plans a meal {page.Notice.Text}");
    }

    public static async Task TapKey(SceneTree tree, Key key)
    {
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
        await SmokeChecks.PhysicsFrames(tree, 1);
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key });
        await SmokeChecks.PhysicsFrames(tree, 1);
    }

    private static Button? FocusedButton(PageScreen page) =>
        page.Actions.GetChildren().OfType<Button>().SingleOrDefault(button => button.HasFocus());
}

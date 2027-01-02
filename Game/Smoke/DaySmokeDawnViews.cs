using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class DaySmokeDawnViews(BreakingBay bay)
{
    public async Task Check(SceneTree tree, PageScreen page)
    {
        var day = bay.Stores.Today.Number;
        await CheckAt(tree, page, new Vector2I(1280, 720));
        await CheckAt(tree, page, new Vector2I(1920, 1080));
        SmokeGui.SizeWindow(tree, new Vector2I(1280, 720));
    }

    private async Task CheckAt(SceneTree tree, PageScreen page, Vector2I size)
    {
        var day = bay.Stores.Today.Number;
        SmokeGui.SizeWindow(tree, size);
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(bay.Story.Map.Visible, true, "whether Dawn opens the ring scan");
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether Ring scan keeps Dawn behind its view");
        await NightPageChecks.TapKey(tree, Key.Escape);
        SmokeChecks.ExpectEqual(bay.Story.Map.Visible, false, "whether Escape closes the ring scan");
        SmokeChecks.ExpectEqual(page.Headline.Text.StartsWith($"Dawn, day {day}", System.StringComparison.Ordinal),
            true, "whether closing Ring scan returns to Dawn");
        await SmokeGui.Click(tree, FindAction(page, "Buyers' price board"));
        ExpectPriceBoard(page, day);
        await SmokeGui.Click(tree, FindAction(page, "Back to hab"));
        SmokeChecks.ExpectEqual(page.Headline.Text.StartsWith($"Dawn, day {day}", System.StringComparison.Ordinal),
            true, "whether Back to hab restores the Dawn view");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Number, day, "whether Dawn views leave the day unchanged");
    }

    private static void ExpectPriceBoard(PageScreen page, int day)
    {
        SmokeChecks.ExpectEqual(page.Headline.Text, $"Buyers' price board, day {day}",
            "whether the buyer board shows its own heading");
        SmokeChecks.ExpectEqual(page.Cards.GetChildCount() > 0, true, "whether buyer prices have readable rows");
        SmokeChecks.ExpectEqual(page.Actions.GetChildren().OfType<Button>().Any(button => button.Text == "Back to hab"),
            true, "whether the buyer board offers a return to the hab");
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);
}

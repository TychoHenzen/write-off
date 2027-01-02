using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class DaySmokeNight(BreakingBay bay)
{
    private BreakingBay Bay { get; } = bay;

    public async Task NightAndDawn(SceneTree tree, PageScreen page)
    {
        await ReviewNight(tree, page);
        await CancelAndEscape(tree, page);
        await ChooseShortSleep(tree, page);
    }

    private async Task ReviewNight(SceneTree tree, PageScreen page)
    {
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        ExpectNightCards(page);
        await NightPageChecks.CheckKeyboardNavigation(tree, page);
        SmokeChecks.ExpectEqual(page.Notice.Text.Contains("Meal planned:"), true,
            $"the cooked meal result {page.Notice.Text}");
        await SmokeGui.Click(tree, FindAction(page, "Review finds"));
        SmokeChecks.ExpectEqual(page.Headline.Text, "Today's finds", "the day-find review page");
        NightPageChecks.ExpectFindCards(Bay, page);
        await SmokeGui.Click(tree, FindAction(page, "Close"));
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        await SmokeChecks.Tap(tree, UiActions.OpenSupplies);
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether disabled supplies leave the night page open");
        SmokeChecks.ExpectEqual(page.Cards.GetChildCount(), 8, "whether night needs remain open");
        await CheckModalIsolation(tree);
    }

    private void ExpectNightCards(PageScreen page)
    {
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether the night screen is up after end day");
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
        SmokeChecks.ExpectEqual(FindAction(page, "Supplies (Tender away)").Disabled, true,
            "whether unavailable supplies are disabled at night");
    }

    private async Task CheckModalIsolation(SceneTree tree)
    {
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "whether the night page owns gameplay input");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = true });
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection.Tool.ToString(), "Driver",
            "whether gameplay tool selection leaks behind the night page");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = false });
    }

    private async Task CancelAndEscape(SceneTree tree, PageScreen page)
    {
        var night = Bay.Stores.Today;
        await NightPageChecks.CancelByKeyboard(tree, page);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether cancelling the night view closes it");
        SmokeChecks.ExpectEqual(Bay.Stores.Today, night, "the day after cancelling sleep");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        var day = Bay.Stores.Today.Number;
        await NightPageChecks.TapKey(tree, Key.Escape);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether Escape closes the night view");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day, "whether Escape leaves the day unchanged");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "whether Escape restores gameplay input");
        SmokeChecks.ExpectEqual(Bay.Story.Map.Visible, false, "whether Escape opens the ring scan");
        await StationSmokeEvidence.Capture(tree, "night-escape-return");
    }

    private static async Task ChooseShortSleep(SceneTree tree, PageScreen page)
    {
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        await SmokeGui.Click(tree, FindAction(page, "Sleep 4 hours"));
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);

}

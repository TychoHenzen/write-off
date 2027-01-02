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

internal sealed class SupplyPurchaseChecks(BreakingBay bay, PageScreen page)
{
    public async Task BuyWithoutCredits(SceneTree tree)
    {
        var before = bay.Stores.Today;
        bay.Stores.Track(before with { Credits = 0 });
        await Tap(tree, UiActions.OpenSupplies);
        await Tap(tree, UiActions.BuySupply);
        ExpectNews("and you hold 0 cr");
        ExpectEqual(bay.Stores.Today.Stored, before.Stored, "the stores after a purchase without credits");
        PageChecks.ExpectFits(page);
        await Tap(tree, UiActions.OpenSupplies);
        bay.Stores.Track(before);
    }

    public async Task BuyBulkWater(SceneTree tree)
    {
        SmokeGui.SizeWindow(tree, new Vector2I(1280, 720));
        await PhysicsFrames(tree, 2);
        var before = bay.Stores.Today;
        await Tap(tree, UiActions.OpenSupplies);
        await Activate(tree, "Next need");
        await Activate(tree, "Next option");
        var selected = page.Cards.GetChildren().OfType<PanelContainer>()
            .Single(card => card.Modulate != Colors.White);
        var heading = ((VBoxContainer)selected.GetChild(0)).GetChild<Label>(0).Text;
        ExpectEqual(heading, "Water", $"the need selected by its button: {heading}");
        await Activate(tree, "Buy selected");
        var after = bay.Stores.Today;
        var litres = 5 * DataFiles.Load<SurvivalTunables>("survival.json").DailyWaterLitres;
        ExpectAbove((float)(after.Stored.WaterLitres - before.Stored.WaterLitres), (float)litres - 0.01f, "water");
        ExpectBelow((float)after.Credits, (float)before.Credits, "the credits after buying");
        ExpectEqual(after.Stored with { WaterLitres = before.Stored.WaterLitres }, before.Stored, "the other stores");
        ExpectNews("Bought Bulk tank (water)");
        PageChecks.ExpectFits(page);
        await Tap(tree, UiActions.OpenSupplies);
    }

    private async Task Activate(SceneTree tree, string label)
    {
        var button = page.Actions.GetChildren().OfType<Button>().Single(action => action.Text == label);
        var pressed = false;
        button.Pressed += () => pressed = true;
        await SmokeGui.Click(tree, button);
        ExpectEqual(pressed, true, $"whether the mouse activates {label}");
    }

    private void ExpectNews(string words) => ExpectEqual(
        (page.Notice.Visible ? page.Notice.Text : string.Empty).Contains(words, StringComparison.Ordinal), true,
        $"whether '{page.Notice.Text}' says '{words}'");
}

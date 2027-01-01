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

/// <summary>What the checks of the Tender's supply screen share: opening it, reading it and buying on it.</summary>
public sealed class SupplyScreenChecks(BreakingBay bay, PageScreen page)
{
    private static readonly string[] Needs =
        ["Food", "Water", "Oxygen", "Power", "Shuttle fuel", "Suit and tool stock", "Medical"];

    /// <summary>
    /// Checks that the page up lists each of the seven needs with two or more priced options under it, and that all of
    /// it is in the window with no line wrapped.
    /// </summary>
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

        ExpectFits(page);
    }

    /// <summary>Checks that the open page is inside the window and none of its lines had to wrap.</summary>
    public static void ExpectFits(PageScreen page)
    {
        var window = page.GetViewport().GetVisibleRect();
        ExpectEqual(window.Encloses(page.GetGlobalRect()), true,
            $"whether page {page.GetGlobalRect()} is inside the window {window}");
        ExpectEqual(page.Body.GetLineCount(), page.Text.Split('\n').Length, $"the lines drawn of {page.Text}");
    }

    /// <summary>Opens the supply screen and leaves it again, and checks that nothing was charged or stored.</summary>
    public async Task SkipACall(SceneTree tree)
    {
        var before = bay.Stores.Today;
        await Tap(tree, UiActions.OpenSupplies);
        ExpectSevenNeeds();
        await CheckLayout(tree, new Vector2I(1280, 720));
        await CheckLayout(tree, new Vector2I(1920, 1080));
        await SmokeGui.Click(tree, page.Actions.GetChildren().OfType<Button>()
            .Single(button => button.Text == "Cancel"));
        ExpectEqual(page.IsOpen, false, "whether the supply screen is put away");
        ExpectEqual(bay.Stores.Today, before, "the day after a skipped call");
    }

    private async Task CheckLayout(SceneTree tree, Vector2I size)
    {
        SmokeGui.SizeWindow(tree, size);
        await PhysicsFrames(tree, 2);
        ExpectEqual(size.X >= 1280, true, "whether the station view uses a supported width");
        ExpectEqual(page.GetGlobalRect().Size.X <= size.X, true, $"whether the page fits at {size}");
        ExpectEqual(page.Actions.GetChildCount() > 0, true, $"whether controls are visible at {size}");
    }

    /// <summary>Tries to buy the marked option with no credits, and checks that the screen says why not.</summary>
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

    private void ExpectNews(string words)
    {
        var news = page.Notice.Visible ? page.Notice.Text : string.Empty;
        ExpectEqual(news.Contains(words, StringComparison.Ordinal), true, $"whether '{news}' says '{words}'");
    }

    /// <summary>Marks the bulk water tank with the arrow keys, buys it, and checks what it cost and added.</summary>
    public async Task BuyBulkWater(SceneTree tree)
    {
        var before = bay.Stores.Today;
        await Tap(tree, UiActions.OpenSupplies);
        await Tap(tree, UiActions.SupplyDown);
        await Tap(tree, UiActions.SupplyRight);
        ExpectEqual(page.Text.Contains("[Bulk tank, 5 days:"), true, $"the marked option in {page.Text}");
        await Tap(tree, UiActions.BuySupply);
        var after = bay.Stores.Today;
        var litres = 5 * DataFiles.Load<SurvivalTunables>("survival.json").DailyWaterLitres;
        ExpectAbove((float)(after.Stored.WaterLitres - before.Stored.WaterLitres), (float)litres - 0.01f, "water");
        ExpectBelow((float)after.Credits, (float)before.Credits, "the credits after buying");
        ExpectEqual(after.Stored with { WaterLitres = before.Stored.WaterLitres }, before.Stored, "the other stores");
        ExpectNews("Bought Bulk tank (water)");
        ExpectFits(page);
        await Tap(tree, UiActions.OpenSupplies);
    }
}

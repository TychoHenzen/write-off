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
        StationSmokeEvidence.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var page = Bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        var wreck = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        var before = Bay.Stores.Today.Stored.FoodKcal;
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether a page is up at the start of the day");
        await SmokeChecks.Tap(tree, "dev_sort_stock");

        await new DaySmokeNight(Bay).NightAndDawn(tree, page);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, 2, "the day after sleeping");
        ExpectDawn(page, before);
        await new DaySmokeDawnViews(Bay).Check(tree, page);
        await ContinueDay(tree, page, wreck);
        SmokeChecks.Pass(this);
    }

    private void ExpectDawn(PageScreen page, double before)
    {
        var dawn = page.Headline.Text;
        var hab = dawn.StartsWith("Dawn, day 2", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(hab, true, $"the dawn's hab view {dawn}");
        SmokeChecks.ExpectEqual(page.Cards.GetChildren().OfType<PanelContainer>().Count() >= 7, true,
            "whether the dawn view shows the station needs and stock");
        SmokeChecks.ExpectEqual(page.Text.Contains("Tender next calls"), true,
            $"the dawn's Tender status {page.Text}");
        SmokeChecks.ExpectEqual(
            page.Notice.Text.Contains("Used "), true, $"the dawn's sleep consequences {page.Notice.Text}");
        SmokeChecks.ExpectAbove((float)Bay.Player.Tired.Tiredness.State.TiredSeconds, 0,
            "the tiredness after choosing a short night");
        var eaten = before - Bay.Stores.Today.Stored.FoodKcal;
        var daily = DataFiles.Load<SurvivalTunables>("survival.json").DailyFoodKcal;
        SmokeChecks.ExpectBelow((float)Math.Abs(eaten - daily), Rounding, "how far the food eaten is from a day's");
    }

    private async Task ContinueDay(SceneTree tree, PageScreen page, Node wreck)
    {
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether the dawn's page is put away by the end-day key");
        await DaySmokeChecks.ExpectCuttingGoesOn(Bay, tree, wreck);
    }

}

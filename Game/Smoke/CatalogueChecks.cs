using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>What the checks of the Tender's catalogue share: reading its paybacks and building on it.</summary>
public sealed class CatalogueChecks(BreakingBay bay, PageScreen page)
{
    /// <summary>
    /// Opens the catalogue and checks that each module shows a payback in days, builds the marked recycler, and checks
    /// what it cost, that the page reads it as installed and that the station then uses less water. Leaves the day as
    /// it was.
    /// </summary>
    public async Task BuildTheRecycler(SceneTree tree)
    {
        var before = bay.Stores.Today;
        bay.Stores.Track(before with { Credits = 100 });
        await Tap(tree, UiActions.OpenCatalogue);
        ExpectEqual(page.Text.Split("pays back in ").Length - 1, 3, $"the paybacks in {page.Text}");
        ExpectEqual(page.Text.Contains("[Water recycler:"), true, $"the marked module in {page.Text}");
        SupplyScreenChecks.ExpectFits(page);

        await Tap(tree, UiActions.BuySupply);
        var built = bay.Stores.Today;
        ExpectEqual(built.Modules.Count, 1, "the modules built");
        ExpectBelow((float)built.Credits, 100f, "the credits after building");
        var news = page.Notice.Visible ? page.Notice.Text : string.Empty;
        ExpectEqual(news.Contains("Built Water recycler", StringComparison.Ordinal), true, $"the news {news}");
        ExpectEqual(page.Text.Contains("Water recycler: installed"), true, $"the installed module in {page.Text}");
        var base1 = DataFiles.Load<SurvivalTunables>("survival.json").DailyWaterLitres;
        ExpectBelow((float)bay.Stores.Catalogue.Use(built).DailyWaterLitres, (float)base1, "the water a day uses");
        SupplyScreenChecks.ExpectFits(page);

        await Tap(tree, UiActions.OpenCatalogue);
        bay.Stores.Track(before);
    }
}

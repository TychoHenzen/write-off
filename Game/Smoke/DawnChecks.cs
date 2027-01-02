using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Ring;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>What the dawn's page tells of the night, checked against what the night brought.</summary>
public sealed class DawnChecks(BreakingBay bay, RingField ring)
{
    private const double LeastDays = 2;

    private readonly FieldTunables _field = DataFiles.Load<FieldTunables>("field.json");
    private readonly SurvivalTunables _daily = DataFiles.Load<SurvivalTunables>("survival.json");

    /// <summary>Whether the ring is built and holds no wreck the beam can take, so the tug is due at dawn.</summary>
    public bool TugDue => ring.IsBuilt && !Towable;

    private bool Towable => ring.Bodies.Any(body => !_field.TooBig(body.Mass));

    /// <summary>Sleeps to the next dawn, checks its page and puts it away.</summary>
    public async Task Sleep(SceneTree tree)
    {
        var night = new Overnight(Waking.Slept, TugDue);
        await Tap(tree, UiActions.EndDay);
        await Tap(tree, UiActions.EndDay);
        Expect(night);
        await Tap(tree, UiActions.EndDay);
    }

    /// <summary>
    /// Checks that the open dawn page is inside the window and tells of a rescue and of a fresh hauler only when
    /// <paramref name="night"/> had them, and that a fresh hauler left the ring a wreck the beam can take.
    /// </summary>
    public void Expect(Overnight night)
    {
        var page = bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        var news = page.Notice.Visible ? page.Notice.Text : string.Empty;
        var rescued = night.Waking == Waking.Rescued;
        ExpectEqual(Tells(news, "Your distress call was answered"), rescued, $"a rescue told in '{news}'");
        ExpectEqual(Tells(news, "at least 2 days of food, water and oxygen"), rescued, $"the days in '{news}'");
        ExpectEqual(Tells(news, "fresh hauler"), night.FreshHauler, $"the tug's hauler told in '{news}'");
        ExpectEqual(Towable || !night.FreshHauler, true, "whether the fresh hauler can be towed");
        ExpectStores(night.Waking);
        var window = page.GetViewport().GetVisibleRect();
        ExpectEqual(window.Encloses(page.GetGlobalRect()), true,
            $"whether dawn page {page.GetGlobalRect()} is inside the window {window}");
    }

    // A rescue never leaves less than the fewest days of any store.
    private void ExpectStores(Waking waking)
    {
        if (waking != Waking.Rescued)
        {
            return;
        }

        var held = bay.Stores.Today.Stored;
        var days = Math.Min(
            held.FoodKcal / _daily.DailyFoodKcal,
            Math.Min(held.WaterLitres / _daily.DailyWaterLitres, held.OxygenKg / _daily.DailyOxygenKg));
        ExpectAbove((float)days, (float)LeastDays - 0.001f, "the days of supplies after the rescue");
    }

    private static bool Tells(string news, string words) => news.Contains(words, StringComparison.Ordinal);
}

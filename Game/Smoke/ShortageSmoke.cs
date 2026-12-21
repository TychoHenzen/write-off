using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted run that starts with a day of supplies and never sells. The player runs out, the distress call comes,
/// and they wake with at least 2 days of supplies and nothing in the jaws. The run goes on with a hauler brought home
/// after each rescue, and the night screen of day 7 is reached.
/// </summary>
public partial class ShortageSmoke : Node
{
    private const int Days = 7;
    private const double LeastDays = 2;

    // The suit's last minutes of air are 10 s of play, so at 20 times the clock they are gone within 40 frames.
    private const double Speed = 20;
    private const int LowAirFrames = 40;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var daily = DataFiles.Load<SurvivalTunables>("survival.json");
        StartWithOneDay(daily);
        var rescues = 0;
        while (Bay.Stores.Today.Number < Days)
        {
            if (!SuitAir.InUse(Bay.Stores.Today.Stored))
            {
                await StationChecks.EndDays(tree, 1);
                continue;
            }

            await Rescued(tree, daily);
            rescues++;
            // A player who was rescued can still go and fetch a wreck, so running short is never a dead end.
            await DayRun.BringHome(Bay, Hangar);
        }

        SmokeChecks.ExpectAbove(rescues, 1, "the rescues of a run that never sells");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        PageChecks.ExpectHeadline(Bay.Hud.GetNode<PageScreen>("PageLayer/Page"));
        SmokeChecks.Pass(this);
    }

    private void StartWithOneDay(SurvivalTunables daily)
    {
        var today = Bay.Stores.Today;
        Bay.Stores.Track(today with
        {
            Credits = 0,
            Stored = today.Stored with
            {
                FoodKcal = daily.DailyFoodKcal,
                WaterLitres = daily.DailyWaterLitres,
                OxygenKg = daily.DailyOxygenKg,
            },
        });
    }

    private async Task Rescued(SceneTree tree, SurvivalTunables daily)
    {
        var day = Bay.Stores.Today.Number;
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
        await StationChecks.PlayFast(tree, Speed, LowAirFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day + 1, "the day after the suit air ran out");
        var notice = Bay.Hud.Rescue.Text;
        var called = notice.Contains("distress call", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(called, true, $"whether a distress call is told of in {notice}");
        ExpectStores(daily);
        DockChecks.ExpectEmptyJaws(Bay);
        // The dawn's price board is up after a rescue, as after a night's sleep.
        await SmokeChecks.Tap(tree, UiActions.EndDay);
    }

    private void ExpectStores(SurvivalTunables daily)
    {
        var held = Bay.Stores.Today.Stored;
        var days = Math.Min(
            held.FoodKcal / daily.DailyFoodKcal,
            Math.Min(held.WaterLitres / daily.DailyWaterLitres, held.OxygenKg / daily.DailyOxygenKg));
        SmokeChecks.ExpectAbove((float)days, (float)LeastDays - 0.001f, "the days of supplies after the rescue");
    }
}

using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted run that starts with a day of supplies and never sells, so the distress call comes. The player wakes
/// with at least 2 days of supplies and empty jaws, and the run goes on to the night screen of day 7.
/// </summary>
public partial class ShortageSmoke : Node
{
    private const int Days = 7;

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
        var dawns = new DawnChecks(Bay, Hangar.Ring);
        StartWithOneDay(daily);
        await TowOnSuitAir(tree, dawns);
        var rescues = 0;
        while (Bay.Stores.Today.Number < Days)
        {
            if (!SuitAir.InUse(Bay.Stores.Today.Stored))
            {
                await dawns.Sleep(tree);
                continue;
            }

            await Rescued(tree, dawns);
            rescues++;
            // A player who was rescued can still go and fetch a wreck, so running short is never a dead end.
            await DayRun.BringHome(Bay, Hangar);
        }

        SmokeChecks.ExpectAbove(rescues, 1, "the rescues of a run that never sells");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        PageChecks.ExpectHeadline(Bay.Hud.GetNode<PageScreen>("PageLayer/Page"));
        SmokeChecks.Pass(this);
    }

    // Tows the hauler home on day 1, and the one the tug brings for it on suit air, so the rescue takes that one.
    private async Task TowOnSuitAir(SceneTree tree, DawnChecks dawns)
    {
        await DayRun.BringHome(Bay, Hangar);
        await dawns.Sleep(tree);
        await DayRun.BringHome(Bay, Hangar);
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

    private async Task Rescued(SceneTree tree, DawnChecks dawns)
    {
        var night = new Overnight(Waking.Rescued, dawns.TugDue);
        var day = Bay.Stores.Today.Number;
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
        await StationChecks.PlayFast(tree, Speed, LowAirFrames);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Number, day + 1, "the day after the suit air ran out");
        var notice = Bay.Hud.Rescue.Text;
        var called = notice.Contains("distress call", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(called, true, $"whether a distress call is told of in {notice}");
        DockChecks.ExpectEmptyJaws(Bay);
        dawns.Expect(night);
        // The dawn's price board is up after a rescue, as after a night's sleep.
        await SmokeChecks.Tap(tree, UiActions.EndDay);
    }
}

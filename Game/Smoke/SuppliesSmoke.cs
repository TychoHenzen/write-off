using System;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the station details available on demand beside the suit instruments. The
/// controls sheet stays hidden until requested. A day ended on fresh food lowers each
/// store by a day's use, raises morale, charges nothing and moves the panel on to day 2.
/// </summary>
public partial class SuppliesSmoke : Node
{
    // How far a store shown on the panel may be from the exact figure: the panel rounds to two decimals at most.
    private const float Rounding = 0.01f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var help = $"{Bay.Hud.HelpPrimary.Text}\n{Bay.Hud.HelpSecondary.Text}";
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Visible, false, "whether controls stay hidden at spawn");
        SmokeChecks.ExpectEqual(Bay.Hud.Supplies.Visible, false, "whether station details stay hidden at spawn");
        SmokeChecks.ExpectEqual(Bay.Hud.ToolChoices.GetChildCount(), 4, "the visual tool slots");
        SmokeChecks.ExpectEqual(Bay.Hud.OxygenReserve.Value, 100.0, "the full suit reserve gauge");
        SmokeChecks.ExpectEqual(Bay.Hud.HealthGauge.Value, 100.0, "the full health gauge");
        SmokeChecks.ExpectEqual(help.Contains("Switch diet"), false, "whether the help still lists a diet key");
        SmokeChecks.ExpectEqual(help.Contains("Enter    End the day"), true, "the end of day key in the help");
        ExpectClear();
        SmokeChecks.ExpectEqual(Line("Day"), "Day 1", "the panel's day");
        SmokeChecks.ExpectEqual(Line("Next"), "Next meal: standard packs", "the panel's meal at spawn");

        var daily = DataFiles.Load<SurvivalTunables>("survival.json");
        var today = Bay.Stores.Today;
        Bay.Stores.Track(today with { Stored = today.Stored.PlusMeals(FoodGrade.Fresh, daily.DailyFoodKcal) });
        SmokeChecks.ExpectEqual(Line("Next"), "Next meal: fresh food", "the panel's meal with fresh food in store");
        var before = PanelReadings.Of(Bay);
        await StationChecks.EndDays(tree, 1);
        var after = PanelReadings.Of(Bay);

        SmokeChecks.ExpectEqual(Line("Day"), "Day 2", "the panel's day after the end of day key");
        ExpectDrop("food", before.Food - after.Food, daily.DailyFoodKcal);
        ExpectDrop("water", before.Water - after.Water, daily.DailyWaterLitres);
        ExpectDrop("oxygen", before.Oxygen - after.Oxygen, daily.DailyOxygenKg);
        ExpectDrop("power", before.Power - after.Power, daily.DailyPowerKwh);
        ExpectDrop("suit stock", before.SuitStock - after.SuitStock, daily.DailySuitKits);
        ExpectDrop("morale", after.Morale - before.Morale, daily.FreshFoodMorale);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Credits, today.Credits, "the credits after a day with nothing bought");
        SmokeChecks.Pass(this);
    }

    // The panel overlaps none of the HUD's other text, and the help, two lines longer, still clears the speed.
    private void ExpectClear()
    {
        var hud = Bay.Hud;
        var panel = hud.Supplies.GetGlobalRect();
        foreach (var other in new Control[]
        {
            hud.Nameplate, hud.Inspection, hud.Tool, hud.Work, hud.Alert, hud.Vitals, hud.Speed,
        })
        {
            var overlaps = panel.Intersects(other.GetGlobalRect());
            SmokeChecks.ExpectEqual(overlaps, false, $"whether the supplies panel covers {other.Name}");
        }

        var screen = Bay.GetViewport().GetVisibleRect();
        SmokeChecks.ExpectEqual(screen.Encloses(panel), true, "whether the supplies panel is on screen");
    }

    // How far a store or morale moved over the day, against what a day should move it.
    private static void ExpectDrop(string what, double change, double expected)
    {
        var off = (float)Math.Abs(change - expected);
        SmokeChecks.ExpectBelow(off, Rounding, $"how far the {what} change of {change} misses {expected}");
    }

    private string Line(string start) => PanelReadings.Line(Bay, start);
}

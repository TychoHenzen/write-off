using System;
using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the supplies panel, which is on the HUD from spawn beside the ship's readout, the speed and the
/// key help without covering any of them. The help lists the diet and end of day keys, and a day ended on fresh food
/// lowers each store by a day's use, raises morale, adds the day's food to what was spent and moves the panel on to
/// day 2.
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
        var help = Bay.Hud.Help.Text;
        SmokeChecks.ExpectEqual(help.Contains("V    Switch diet"), true, "the diet key in the help");
        SmokeChecks.ExpectEqual(help.Contains("Enter    End the day"), true, "the end of day key in the help");
        ExpectClear();
        SmokeChecks.ExpectEqual(Line("Day"), "Day 1", "the panel's day");
        SmokeChecks.ExpectEqual(Line("Diet:"), "Diet: ration bricks", "the panel's diet at spawn");

        await SmokeChecks.Tap(tree, UiActions.SwitchDiet);
        SmokeChecks.ExpectEqual(Line("Diet:"), "Diet: fresh food", "the panel's diet after the diet key");
        var before = Readings();
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        var after = Readings();

        var daily = DataFiles.Load<SurvivalTunables>("survival.json");
        SmokeChecks.ExpectEqual(Line("Day"), "Day 2", "the panel's day after the end of day key");
        ExpectDrop("food", before.Food - after.Food, daily.DailyFoodKcal);
        ExpectDrop("water", before.Water - after.Water, daily.DailyWaterLitres);
        ExpectDrop("oxygen", before.Oxygen - after.Oxygen, daily.DailyOxygenKg);
        ExpectDrop("morale", after.Morale - before.Morale, daily.FreshFoodMorale);
        var spent = string.Create(CultureInfo.InvariantCulture, $"Spent on food {daily.FreshFoodCost:N0} cr");
        SmokeChecks.ExpectEqual(Line("Spent"), spent, "the panel's food spent after a day on fresh food");
        SmokeChecks.Pass(this);
    }

    // The panel overlaps none of the HUD's other text, and the help, two lines longer, still clears the speed.
    private void ExpectClear()
    {
        var hud = Bay.Hud;
        var panel = hud.Supplies.GetGlobalRect();
        foreach (var other in new Control[] { hud.Help, hud.Nameplate, hud.Inspection, hud.Tool, hud.Speed })
        {
            var overlaps = panel.Intersects(other.GetGlobalRect());
            SmokeChecks.ExpectEqual(overlaps, false, $"whether the supplies panel covers {other.Name}");
        }

        var crowded = hud.Help.GetGlobalRect().Intersects(hud.Speed.GetGlobalRect());
        SmokeChecks.ExpectEqual(crowded, false, "whether the help covers the speed");
        var screen = Bay.GetViewport().GetVisibleRect();
        SmokeChecks.ExpectEqual(screen.Encloses(panel), true, "whether the supplies panel is on screen");
    }

    // How far a store or morale moved over the day, against what a day should move it.
    private static void ExpectDrop(string what, double change, double expected)
    {
        var off = (float)Math.Abs(change - expected);
        SmokeChecks.ExpectBelow(off, Rounding, $"how far the {what} change of {change} misses {expected}");
    }

    private Panel Readings() =>
        new(Number("Food"), Number("Water"), Number("Oxygen"), Number("Morale"));

    // The first number on the panel's line for a store, such as 13750 for "Food 13,750 kcal, uses 2,750 kcal a day".
    private double Number(string store) =>
        double.Parse(Line(store).Split(' ')[1], NumberStyles.Number, CultureInfo.InvariantCulture);

    private string Line(string start) =>
        Bay.Hud.Supplies.Text.Split('\n').First(line => line.StartsWith(start + " ", StringComparison.Ordinal));

    private readonly record struct Panel(double Food, double Water, double Oxygen, double Morale);
}

using System;
using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the suit air on the supplies panel. The panel leaves it out while the station has oxygen. Once
/// five days have used that up, the panel shows about 3 hours left, and 5 minutes of play later about 1.5 hours.
/// </summary>
public partial class SuitAirSmoke : Node
{
    private const string Start = "Suit air ";
    private const int DaysWithOxygen = 4;

    // 5 minutes of play at 5 s a physics frame, which is the engine's clock sped up 300 times at 60 frames a second.
    private const double Speed = 300;
    private const int FiveMinutesInFrames = 60;

    // The suit air left that counts as 3 hours and as about 1.5 hours, in minutes: a few frames pass before each look.
    private const double FullMinutes = 180;
    private const double HalfMinutes = 90;
    private const float FullSlack = 2;
    private const float HalfSlack = 6;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        for (var day = 0; day < DaysWithOxygen; day++)
        {
            await SmokeChecks.Tap(tree, UiActions.EndDay);
        }

        SmokeChecks.ExpectEqual(SuitAirLine(), null, "the panel's suit air while the station has oxygen");

        await SmokeChecks.Tap(tree, UiActions.EndDay);
        ExpectMinutesLeft(FullMinutes, FullSlack);

        Engine.TimeScale = Speed;
        await SmokeChecks.PhysicsFrames(tree, FiveMinutesInFrames);
        Engine.TimeScale = 1;
        ExpectMinutesLeft(HalfMinutes, HalfSlack);
        SmokeChecks.Pass(this);
    }

    private void ExpectMinutesLeft(double expected, float slack)
    {
        var line = SuitAirLine();
        var missing = $"whether the suit air is missing from the panel, which reads:\n{Bay.Hud.Supplies.Text}\n";
        SmokeChecks.ExpectEqual(line is null, false, missing);
        var off = (float)Math.Abs(Minutes(line!) - expected);
        SmokeChecks.ExpectBelow(off, slack, $"how many minutes \"{line}\" is off {expected} minutes");
    }

    // The panel's line for the suit air, or null when it has none.
    private string? SuitAirLine() =>
        Bay.Hud.Supplies.Text.Split('\n').FirstOrDefault(line => line.StartsWith(Start, StringComparison.Ordinal));

    // The minutes in a line such as "Suit air 1 h 30 min left", which is 90.
    private static double Minutes(string line)
    {
        var words = line[Start.Length..].Split(' ');
        var hours = double.Parse(words[0], CultureInfo.InvariantCulture);
        return (hours * 60) + double.Parse(words[2], CultureInfo.InvariantCulture);
    }
}

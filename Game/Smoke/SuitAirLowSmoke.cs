using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the debug input <c>dev_suit_air_low</c>. Pressed while the station has oxygen, it leaves the
/// suit tanks full. Pressed once the player lives on suit air, it drops the supplies panel's reading at once to the
/// last 3 minutes, which run out after about 10 seconds of play.
/// </summary>
public partial class SuitAirLowSmoke : Node
{
    private const string SuitAirLow = "dev_suit_air_low";
    private const int StartingDays = 5;

    // "About 10 seconds": at half a second of play a frame, the air must last 8 seconds and be gone within 12.
    private const double Speed = 30;
    private const int EarliestFrames = 16;
    private const int LatestFrames = 24;

    // A few frames pass between a key and the look at the panel, so a reading may already be a minute or so lower.
    private static readonly string[] Full = ["Suit air 3 h 0 min", "Suit air 2 h 59 min", "Suit air 2 h 58 min"];
    private static readonly string[] Low = ["Suit air 0 h 3 min", "Suit air 0 h 2 min"];

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, SuitAirLow);
        for (var day = 0; day < StartingDays; day++)
        {
            await SmokeChecks.Tap(tree, UiActions.EndDay);
        }

        ExpectPanel("full suit tanks after the key was pressed with oxygen in the station", Full);

        await SmokeChecks.Tap(tree, SuitAirLow);
        ExpectPanel("the last 3 minutes of suit air after the key", Low);

        await PlayFast(EarliestFrames);
        ExpectPanel("the same day 8 seconds after the key", "Day 6");
        await PlayFast(LatestFrames - EarliestFrames);
        ExpectPanel("the morning after the rescue 12 seconds after the key", "Day 7");
        SmokeChecks.Pass(this);
    }

    private async Task PlayFast(int frames)
    {
        Engine.TimeScale = Speed;
        await SmokeChecks.PhysicsFrames(GetTree(), frames);
        Engine.TimeScale = 1;
    }

    // The supplies panel has a line that starts with one of these.
    private void ExpectPanel(string what, params string[] starts)
    {
        var panel = Bay.Hud.Supplies.Text;
        var shown = starts.Any(start => $"\n{panel}".Contains($"\n{start}", StringComparison.Ordinal));
        SmokeChecks.ExpectEqual(shown, true, $"whether the panel shows {what} ({panel.Replace('\n', '|')})");
    }
}

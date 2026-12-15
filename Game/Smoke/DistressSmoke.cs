using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of running out of air. Five days use up the station's starting stores, and the player then lives
/// on suit tanks for about 10 minutes of play with the wreck still in the jaws. Then the rescue comes: the next
/// morning the jaws are empty, and each store holds the 2 days that a rescue never leaves the player below.
/// </summary>
public partial class DistressSmoke : Node
{
    private const int StartingDays = 5;
    private const string LastDay = "Day 6";
    private const string NextMorning = "Day 7";

    // "About 10 minutes": at 5 s of play a frame, the suit air must last 9 minutes and be gone within 11.
    private const double Speed = 300;
    private const double EarliestSeconds = 540;
    private const double LatestSeconds = 660;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        for (var day = 0; day < StartingDays; day++)
        {
            await SmokeChecks.Tap(tree, UiActions.EndDay);
        }

        ExpectPanel(LastDay, "Oxygen 0 kg");

        await Play(EarliestSeconds);
        ExpectPanel(LastDay);
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, true, "whether the jaws hold the wreck after 9 minutes on suit air");

        await Play(LatestSeconds - EarliestSeconds);
        ExpectPanel(NextMorning, "Food 5,500 kcal", "Water 8 L", "Oxygen 1.7 kg");
        DockChecks.ExpectEmptyJaws(Bay);
        SmokeChecks.Pass(this);
    }

    // Lets some seconds of play pass, with the engine's clock sped up.
    private async Task Play(double seconds)
    {
        Engine.TimeScale = Speed;
        await SmokeChecks.PhysicsFrames(GetTree(), (int)(seconds * Engine.PhysicsTicksPerSecond / Speed));
        Engine.TimeScale = 1;
    }

    // The supplies panel has a line that starts with each of these.
    private void ExpectPanel(params string[] starts)
    {
        var panel = Bay.Hud.Supplies.Text;
        foreach (var start in starts)
        {
            var shown = panel.Split('\n').Any(line => line.StartsWith(start, StringComparison.Ordinal));
            SmokeChecks.ExpectEqual(shown, true, $"whether \"{start}\" shows on the panel, which reads:\n{panel}\n");
        }
    }
}

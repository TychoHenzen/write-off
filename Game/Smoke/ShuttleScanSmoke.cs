using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the suit boards the shuttle parked beside the spawn, launches it into the ring, runs a long-range
/// scan of the wreck ahead and a close pass, and each panel reads every value as a range. Then it flies home and the
/// player leaves the shuttle.
/// </summary>
public partial class ShuttleScanSmoke : Node
{
    // The close pass flies in from about 75 m at 50 m/s, so it arrives well inside this many frames.
    private const int PassFrames = 600;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var craft = Hangar.Craft;
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Boarded, "the shuttle after the board key");
        SmokeChecks.ExpectEqual(GetViewport().GetCamera3D(), craft.Cockpit, "the camera once aboard");
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Flying, "the shuttle after the launch key");
        SmokeChecks.ExpectAbove(craft.GlobalPosition.DistanceTo(Bay.GlobalPosition), 1000, "how far out it flew");

        await SmokeChecks.Tap(tree, UiActions.LongRangeScan);
        ExpectRanges(Cockpit.LongRange, "mass", "silhouette length", "silhouette width", "rough age", "power");
        await SmokeChecks.Tap(tree, UiActions.ClosePass);
        await PassBy(tree, craft);
        ExpectRanges(Cockpit.ClosePass, "  ", "sealed rooms", "pressurised rooms", "hazards");
        SmokeChecks.ExpectBelow(craft.GlobalPosition.DistanceTo(Hangar.Ring.Middles[0]), 60, "the pass's distance");

        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Parked, "the shuttle after flying home and leaving");
        SmokeChecks.ExpectEqual(GetViewport().GetCamera3D(), Hangar.Seat.SuitCamera, "the camera once outside");
        SmokeChecks.Pass(this);
    }

    private static async Task PassBy(SceneTree tree, ShuttleCraft craft)
    {
        for (var frame = 0; frame < PassFrames && craft.Passing; frame++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
    }

    // Each named reading has a line of its own on the panel, and that line gives a range.
    private static void ExpectRanges(Label panel, params string[] readings)
    {
        SmokeChecks.ExpectEqual(panel.IsVisibleInTree(), true, $"whether the panel of {readings[0]} shows");
        var lines = panel.Text.Split('\n');
        foreach (var reading in readings)
        {
            var line = lines.FirstOrDefault(each => each.StartsWith(reading, System.StringComparison.Ordinal)) ?? "";
            SmokeChecks.ExpectEqual(line.Contains(", give or take "), true, $"whether \"{line}\" is a range");
        }
    }
}

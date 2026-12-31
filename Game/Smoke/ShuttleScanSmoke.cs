using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the suit boards the shuttle parked beside the spawn and launches it, the thrusters lift it off
/// its pad, a long-range scan reads the wreck ahead from the bay, and a close pass reads it from near by. Each panel
/// reads every value as a range. Then it flies home and the player leaves the shuttle.
/// </summary>
public partial class ShuttleScanSmoke : Node
{
    // The close pass flies in from about 115 m at 50 m/s, so it arrives well inside this many frames.
    private const int PassFrames = 600;

    // Thrust lifts the shuttle by 8 m/s each second, so a second and a half of it lifts the shuttle about 9 m.
    private const int LiftFrames = 90;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    [Export]
    public ShuttleScanner Scanner { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await Launch(tree, Hangar.Craft);
        await Scan(tree, Hangar.Craft);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Parked, "the shuttle after flying home and leaving");
        SmokeChecks.ExpectEqual(GetViewport().GetCamera3D(), Hangar.Seat.SuitCamera, "the camera once outside");
        SmokeChecks.ExpectEqual(Hangar.Craft.IsProcessingUnhandledInput(), false, "whether the shuttle has the mouse");
        SmokeChecks.Pass(this);
    }

    // Boarding hands the shuttle the mouse, and the launch leaves it on its pad for the thrusters to lift it off.
    private async Task Launch(SceneTree tree, ShuttleCraft craft)
    {
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Boarded, "the shuttle after the board key");
        SmokeChecks.ExpectEqual(GetViewport().GetCamera3D(), craft.Cockpit, "the camera once aboard");
        SmokeChecks.ExpectEqual(craft.IsProcessingUnhandledInput(), true, "whether the shuttle takes the mouse aboard");
        var pad = craft.GlobalPosition;
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        SmokeChecks.ExpectEqual(Hangar.Ring.IsBuilt, false, "whether ring construction is still in progress");
        SmokeChecks.ExpectEqual(
            Scanner.Aim().Notice,
            "Ring registry is still being prepared. Try again shortly.",
            "the scan notice while the registry is being prepared");
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectEqual(
            Cockpit.Notice.Text,
            "Ring registry is still being prepared. Try again shortly.",
            "the tow notice while the registry is being prepared");
        await Hangar.Ring.BuildAsync();
        RingReadoutChecks.ExpectReady(Hangar.Ring);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Flying, "the shuttle after the launch key");
        SmokeChecks.ExpectBelow(craft.GlobalPosition.DistanceTo(pad), 0.1f, "how far the launch moved it");
        await SmokeChecks.Hold(tree, "thrust_up", LiftFrames);
        SmokeChecks.ExpectAbove(craft.GlobalPosition.Y - pad.Y, 5, "how high the thrusters lifted it");
    }

    // The long-range scan reads the wreck ahead from the bay, but the close pass needs the shuttle near it.
    private async Task Scan(SceneTree tree, ShuttleCraft craft)
    {
        await SmokeChecks.Tap(tree, UiActions.LongRangeScan);
        ExpectRanges(Cockpit.LongRange, "mass", "silhouette length", "silhouette width", "rough age", "power");
        ExpectRanges(Cockpit.LongRange, "silhouette from above");
        SmokeChecks.ExpectAbove(Cockpit.Outline.CustomMinimumSize.Y, 0, "how tall the silhouette is drawn");
        await SmokeChecks.Tap(tree, UiActions.ClosePass);
        SmokeChecks.ExpectEqual(craft.Passing, false, "whether the shuttle flies itself in from the bay");

        // The flight out takes a minute, so the check sets the shuttle down in the ring, 115 m off the wreck.
        var wreck = Hangar.Ring.Middles[0];
        craft.Place(wreck + new Vector3(0, 6, 115), wreck, ShuttleState.Flying);
        await SmokeChecks.Tap(tree, UiActions.ClosePass);
        await PassBy(tree, craft);
        ExpectRanges(Cockpit.ClosePass, "  ", "sealed rooms", "pressurised rooms", "  fuel", "  reactor");
        SmokeChecks.ExpectBelow(craft.GlobalPosition.DistanceTo(wreck), 60, "the pass's distance");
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

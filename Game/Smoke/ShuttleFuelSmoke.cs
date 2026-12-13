using System.Globalization;
using System.Text.RegularExpressions;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the suit boards the shuttle and launches it, the thrusters lift it off its pad with nothing in
/// tow, and the cockpit's status line names the fuel the flight used, the reaction mass of the distance flown.
/// </summary>
public partial class ShuttleFuelSmoke : Node
{
    // Thrust lifts the shuttle by 8 m/s each second, so a second and a half of it lifts the shuttle about 9 m.
    private const int LiftFrames = 90;

    // The reading may round to a tenth of a kg, and the lift burns about 0.18 kg.
    private const float Tolerance = 0.06f;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var craft = Hangar.Craft;
        var fuel = new ShuttleFuel(DataFiles.Load<ShuttleTunables>("shuttle.json"));
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var pad = craft.GlobalPosition;
        await SmokeChecks.Hold(tree, "thrust_up", LiftFrames);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var expected = (float)fuel.Burn(craft.GlobalPosition.DistanceTo(pad), 0);
        await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        var used = FuelUsed(Cockpit.Status.Text);
        SmokeChecks.ExpectAbove(used, 0, $"the fuel used that \"{Cockpit.Status.Text}\" names");
        SmokeChecks.ExpectBelow(Mathf.Abs(used - expected), Tolerance, $"how far {used} kg is off {expected} kg");
        SmokeChecks.Pass(this);
    }

    // The status line names the flight's fuel as "fuel used 0.2 kg", or reads as none when it names no fuel.
    private static float FuelUsed(string status)
    {
        var reading = Regex.Match(status, @"fuel used (\d+(?:\.\d+)?) kg", RegexOptions.IgnoreCase);
        return reading.Success ? float.Parse(reading.Groups[1].Value, CultureInfo.InvariantCulture) : -1;
    }
}

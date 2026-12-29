using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the debug inputs of <see cref="SurgeDevKeys"/>, which the E12 capture presses: the first powers
/// the bridge console at 80% condition without undoing a bolt, and the second frees it with the driver, which costs it
/// 40 points and sets sparks off.
/// </summary>
public partial class SurgeDevKeysSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var console = ConsoleBolts.Console;

        await SmokeChecks.Tap(GetTree(), "dev_console_powered");

        var powered = Bay.Ship.Graph.Part(console);
        SmokeChecks.ExpectEqual(powered.Powered, true, "whether the input powered the console");
        SmokeChecks.ExpectEqual(powered.Condition, 0.8, "the powered console's condition");
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.JointsOf(console).Count, 2, "the bolts left on the powered console");

        await SmokeChecks.Tap(GetTree(), "dev_free_console");

        var freed = Bay.Ship.Graph.Part(console);
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.JointsOf(console).Count, 0, "the bolts left on the freed console");
        SmokeChecks.ExpectEqual(System.Math.Round(freed.Condition, 6), 0.4, "the freed console's condition");
        var sparks = CutEffects.Of(Bay.Ship).GetChildCount();
        SmokeChecks.ExpectEqual(sparks > 0, true, "whether the freed console sparked");
        SmokeChecks.Pass(this);
    }
}

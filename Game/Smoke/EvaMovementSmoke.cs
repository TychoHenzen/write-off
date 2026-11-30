using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check for the headless smoke run (<c>tools/godot-smoke/smoke.mjs</c>). It holds the EVA controls the way
/// a player would, and prints <c>SMOKE OK</c> only if the player thrusts forward, rolls right and brakes to a stop.
/// </summary>
public partial class EvaMovementSmoke : Node
{
    private const int HoldFrames = 30;
    private const int BrakeFrames = 60;
    private const float StoppedSpeed = 0.01f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var player = Bay.Player;
        var tree = GetTree();
        await SmokeChecks.Hold(tree, "thrust_forward", HoldFrames);
        SmokeChecks.ExpectBelow(player.Velocity.Z, 0, "the player's Z velocity after forward thrust");
        await SmokeChecks.Hold(tree, "roll_right", HoldFrames);
        SmokeChecks.ExpectAbove(player.Basis.Y.X, 0, "the X of the player's up after rolling right");
        await SmokeChecks.Hold(tree, "brake", BrakeFrames);
        SmokeChecks.ExpectBelow(player.Velocity.Length(), StoppedSpeed, "the player's speed after braking");
        SmokeChecks.Pass(this);
    }
}

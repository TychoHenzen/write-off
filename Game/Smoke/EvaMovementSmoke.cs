using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Player;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check for the headless smoke run (<c>tools/godot-smoke/smoke.mjs</c>). It holds the EVA controls the way
/// a player would, and prints <c>SMOKE OK</c> only if the player thrusts forward, rolls right, keeps rolling after the
/// key is let go, and brakes both the drift and the roll to a stop.
/// </summary>
public partial class EvaMovementSmoke : Node
{
    private const int HoldFrames = 30;
    private const int CoastFrames = 30;
    private const int BrakeFrames = 60;
    private const float StoppedSpeed = 0.01f;
    private const float StoppedUpTurn = 0.001f;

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
        var turned = await UpTurn(player, tree);
        SmokeChecks.ExpectAbove(turned, StoppedUpTurn, "how far the player's up turned after the roll key was let go");
        await SmokeChecks.Hold(tree, "brake", BrakeFrames);
        SmokeChecks.ExpectBelow(player.Velocity.Length(), StoppedSpeed, "the player's speed after braking");
        var stillTurning = await UpTurn(player, tree);
        SmokeChecks.ExpectBelow(stillTurning, StoppedUpTurn, "how far the player's up turned after braking");
        SmokeChecks.Pass(this);
    }

    /// <summary>How far the player's up turns, in radians, over a few frames with no key held.</summary>
    private static async Task<float> UpTurn(EvaPlayer player, SceneTree tree)
    {
        var before = player.Basis.Y;
        await SmokeChecks.PhysicsFrames(tree, CoastFrames);
        return before.AngleTo(player.Basis.Y);
    }
}

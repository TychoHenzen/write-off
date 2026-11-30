using System;
using System.Threading.Tasks;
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
        await Hold(tree, "thrust_forward", HoldFrames);
        Expect(() => player.Velocity.Z < 0, "forward thrust did not push the player toward -Z");
        await Hold(tree, "roll_right", HoldFrames);
        Expect(() => player.Basis.Y.X > 0, "rolling right did not tilt the player's up toward +X");
        await Hold(tree, "brake", BrakeFrames);
        Expect(() => player.Velocity.Length() < StoppedSpeed, "the brake did not stop the player");
        GD.Print($"SMOKE OK: {Name}");
        tree.Quit();
    }

    private static void Expect(Func<bool> holds, string failure)
    {
        if (!holds())
        {
            throw new InvalidOperationException($"SMOKE FAILED: {failure}");
        }
    }

    private static async Task Hold(SceneTree tree, string action, int frames)
    {
        Input.ActionPress(action);
        for (var frame = 0; frame < frames; frame++)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }

        Input.ActionRelease(action);
    }
}

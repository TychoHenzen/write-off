using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks in this folder share: driving input frame by frame, and reporting. A failed expectation
/// names what was measured and the value it had.
/// </summary>
public static class SmokeChecks
{
    /// <exception cref="InvalidOperationException"><paramref name="actual"/> is not the expected value.</exception>
    public static void ExpectEqual<T>(T actual, T expected, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
        {
            throw Failure($"{what} was {actual}, expected {expected}");
        }
    }

    /// <exception cref="InvalidOperationException"><paramref name="actual"/> is not below the limit.</exception>
    public static void ExpectBelow(float actual, float limit, string what)
    {
        if (actual >= limit)
        {
            throw Failure($"{what} was {actual}, expected below {limit}");
        }
    }

    /// <exception cref="InvalidOperationException"><paramref name="actual"/> is not above the limit.</exception>
    public static void ExpectAbove(float actual, float limit, string what)
    {
        if (actual <= limit)
        {
            throw Failure($"{what} was {actual}, expected above {limit}");
        }
    }

    /// <summary>Holds an action down for a number of physics frames, the way a player holds a key.</summary>
    public static async Task Hold(SceneTree tree, StringName action, int frames)
    {
        Input.ActionPress(action);
        await PhysicsFrames(tree, frames);
        Input.ActionRelease(action);
    }

    /// <summary>Presses and releases an action as input events, so nodes reading unhandled input see it.</summary>
    public static async Task Tap(SceneTree tree, StringName action)
    {
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = true });
        await PhysicsFrames(tree, 1);
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
        await PhysicsFrames(tree, 1);
    }

    /// <summary>Prints the line the smoke run looks for, then quits.</summary>
    public static void Pass(Node check)
    {
        GD.Print($"SMOKE OK: {check.Name}");
        check.GetTree().Quit();
    }

    private static InvalidOperationException Failure(string message) => new($"SMOKE FAILED: {message}");

    /// <summary>Waits for a number of physics frames.</summary>
    public static async Task PhysicsFrames(SceneTree tree, int frames)
    {
        for (var frame = 0; frame < frames; frame++)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }
    }
}

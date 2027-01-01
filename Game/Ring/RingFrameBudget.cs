using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Godot;

namespace WriteOff.Game.Ring;

/// <summary>Shares a measured main-thread budget across a frame rather than a fixed object count.</summary>
public sealed class RingFrameBudget(Node owner, double millisecondsPerFrame = 4)
{
    private readonly Stopwatch _work = Stopwatch.StartNew();

    // More work per frame only while a fresh save replacement has input disabled.
    public static RingFrameBudget ForRestore(Node owner) =>
        owner.GetParent().ProcessMode == Node.ProcessModeEnum.Disabled ? new(owner, 12) : new(owner);

    public async ValueTask Checkpoint()
    {
        if (_work.Elapsed.TotalMilliseconds < millisecondsPerFrame)
        {
            return;
        }

        if (!GodotObject.IsInstanceValid(owner) || !owner.IsInsideTree())
        {
            throw new OperationCanceledException("The ring left the scene while it was being built.");
        }

        await owner.ToSignal(owner.GetTree(), SceneTree.SignalName.ProcessFrame);
        _work.Restart();
    }
}

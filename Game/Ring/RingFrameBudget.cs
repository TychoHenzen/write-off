using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Godot;

namespace WriteOff.Game.Ring;

/// <summary>Shares a measured main-thread construction budget across a frame, rather than a fixed count of objects.</summary>
public sealed class RingFrameBudget(Node owner)
{
    private const double MillisecondsPerFrame = 4;
    private readonly Stopwatch _work = Stopwatch.StartNew();

    public async ValueTask Checkpoint()
    {
        if (_work.Elapsed.TotalMilliseconds < MillisecondsPerFrame)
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

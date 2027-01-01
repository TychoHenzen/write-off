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

        await owner.ToSignal(owner.GetTree(), SceneTree.SignalName.ProcessFrame);
        _work.Restart();
    }
}

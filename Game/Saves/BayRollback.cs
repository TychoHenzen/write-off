using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Saves;

/// <summary>Retains the detached original during a replacement, or releases it when the fresh scene exits.</summary>
internal sealed record BayRollback(SaveDesk Desk, BreakingBay Original, SceneTree Tree, bool WasCurrentScene)
{
    public void ReleaseDetached()
    {
        if (GodotObject.IsInstanceValid(this.Original) && !this.Original.IsInsideTree())
        {
            this.Original.Free();
        }
    }
}

using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>What the player's crosshair rests on, within the board's reach.</summary>
public static class BoardAim
{
    /// <summary>
    /// The card of the pin in the crosshair <paramref name="reach"/> metres ahead, or null when the player is awake
    /// but looks at none, or sits in the shuttle, or dozes.
    /// </summary>
    public static PinBody? Pin(BreakingBay bay, float reach)
    {
        var player = bay.Player;
        if (!player.Tools.Camera.Current || player.Tired.ControlResponse <= 0)
        {
            return null;
        }

        var hit = ToolAim.Cast(player.Tired.Aim(player.Tools.Camera), reach, player.GetRid());
        return hit.Count > 0 ? hit["collider"].AsGodotObject() as PinBody : null;
    }
}

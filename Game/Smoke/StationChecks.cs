using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>What the checks of the station's air share: ending days, playing fast and reading the panel.</summary>
public static class StationChecks
{
    private const int PressesPerDay = 3;

    /// <summary>
    /// Ends a number of days, three presses of the end of day key each: the first opens the night screen, the second
    /// sleeps until dawn, and the third puts the dawn's price board away.
    /// </summary>
    public static async Task EndDays(SceneTree tree, int days)
    {
        for (var press = 0; press < days * PressesPerDay; press++)
        {
            await SmokeChecks.Tap(tree, UiActions.EndDay);
        }
    }

    /// <summary>Waits for some physics frames with the clock sped up <paramref name="speed"/> times.</summary>
    public static async Task PlayFast(SceneTree tree, double speed, int frames)
    {
        Engine.TimeScale = speed;
        await SmokeChecks.PhysicsFrames(tree, frames);
        Engine.TimeScale = 1;
    }

    /// <summary>The supplies panel's first line with this <paramref name="start"/>, or null.</summary>
    public static string? PanelLine(BreakingBay bay, string start) =>
        bay.Hud.Supplies.Text.Split('\n').FirstOrDefault(line => line.StartsWith(start, StringComparison.Ordinal));
}

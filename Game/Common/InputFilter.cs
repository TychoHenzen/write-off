using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Common;

internal static class InputFilter
{
    public static readonly StringName[] GlobalActions =
        [UiActions.ReleaseMouse, UiActions.ToggleHelp, UiActions.RingMap, UiActions.ToggleStationStatus,
        UiActions.ToggleStructureOverlay, UiActions.ToggleMaterialOverlay];

    public static bool Allows(InputEvent input, IEnumerable<HashSet<StringName>> actions) =>
        System.Array.Exists(GlobalActions, action => input.IsActionPressed(action)) ||
        actions.SelectMany(allowed => allowed).Any(action => input.IsActionPressed(action));

    public static bool AllowsMouse(InputEvent input, bool mouseOverlay) => input is InputEventMouse && mouseOverlay;
}

using System.Collections.Generic;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Bay;

internal sealed class DayCycleInput(PageScreen page, ShuttleHangar hangar, DayDesk desk,
    IReadOnlyDictionary<StringName, System.Action> keys, System.Func<bool> mapOpen)
{
    public void Handle(InputEvent input, Viewport viewport)
    {
        if (page.IsOpen && !mapOpen() && input.IsActionPressed(UiActions.ReleaseMouse))
        {
            desk.Close();
            viewport.SetInputAsHandled();
            return;
        }

        if (hangar.State != ShuttleState.Parked)
        {
            ClosePageFromShuttle(input);
            return;
        }

        foreach (var key in keys)
        {
            if (input is InputEventKey && page.GetViewport().GuiGetFocusOwner() is Button &&
                key.Key == UiActions.EndDay)
            {
                continue;
            }

            if (input.IsActionPressed(key.Key))
            {
                key.Value();
            }
        }
    }

    private void ClosePageFromShuttle(InputEvent input)
    {
        if (input.IsActionPressed(UiActions.EndDay))
        {
            desk.Close();
        }
    }
}

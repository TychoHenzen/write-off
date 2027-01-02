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
        if (HandleDeskClose(input, viewport) || HandleShuttle(input))
        {
            return;
        }

        HandleKeyboard(input);
    }

    private bool HandleDeskClose(InputEvent input, Viewport viewport)
    {
        if (!page.IsOpen || mapOpen() || !input.IsActionPressed(UiActions.ReleaseMouse))
        {
            return false;
        }

        desk.Close();
        viewport.SetInputAsHandled();
        return true;
    }

    private bool HandleShuttle(InputEvent input)
    {
        if (hangar.State == ShuttleState.Parked)
        {
            return false;
        }

        ClosePageFromShuttle(input);
        return true;
    }

    private void HandleKeyboard(InputEvent input)
    {
        foreach (var key in keys)
        {
            if (input.IsActionPressed(key.Key) && !FocusOwnsReturnKey(input, key.Key))
            {
                key.Value();
            }
        }
    }

    private bool FocusOwnsReturnKey(InputEvent input, StringName action) =>
        input is InputEventKey && action == UiActions.EndDay && page.GetViewport().GuiGetFocusOwner() is Button;

    private void ClosePageFromShuttle(InputEvent input)
    {
        if (input.IsActionPressed(UiActions.EndDay))
        {
            desk.Close();
        }
    }
}

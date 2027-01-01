using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;

/// <summary>Reuses the existing controls and station details panels on demand.</summary>
public sealed class HudOverlays(Control help, Control supplies)
{
    public bool Handle(InputEvent input, bool outside)
    {
        if (input.IsActionPressed(UiActions.ReleaseMouse) && (help.Visible || supplies.Visible))
        {
            Close(help);
            Close(supplies);
            return true;
        }

        if (CanOpen && input.IsActionPressed(UiActions.ToggleHelp))
        {
            Toggle(help, supplies);
            return true;
        }

        if (outside && CanOpen && input.IsActionPressed(UiActions.ToggleStationStatus))
        {
            Toggle(supplies, help);
            return true;
        }

        return false;
    }

    private bool CanOpen => InputOwnership.GameplayEnabled || help.Visible || supplies.Visible;

    public void CloseStatus() => Close(supplies);

    private static void Close(Control panel)
    {
        if (panel.Visible)
        {
            panel.Hide();
            InputOwnership.Close(panel.Name.ToString());
        }
    }

    private static void Toggle(Control panel, Control other)
    {
        if (panel.Visible)
        {
            Close(panel);
            return;
        }

        Close(other);
        panel.Show();
        InputOwnership.Open(panel.Name.ToString());
    }
}

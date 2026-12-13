using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Feedback;

/// <summary>
/// Covers the whole screen under the feedback form. While it shows, play is paused and no click and no key reaches
/// what is behind it, so nothing can change the screen it gives back.
/// </summary>
public partial class FormShield : Control
{
    private (bool Paused, Control? Focus) _before;

    /// <summary>Covers the screen, pauses play, as the suit polls its keys every frame, and frees the mouse.</summary>
    public void Raise()
    {
        _before = (GetTree().Paused, GetViewport().GuiGetFocusOwner());
        Visible = true;
        GetTree().Paused = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    /// <summary>Uncovers the screen and gives back the pause, the mouse and the focus it found.</summary>
    public void Lower()
    {
        Visible = false;
        GetTree().Paused = _before.Paused;
        if (_before.Paused)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        else
        {
            MouseLook.Capture(this);
        }

        _before.Focus?.GrabFocus();
    }

    // The controls on the shield get their input first, and the control itself stops clicks. Keys they leave end here.
    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsVisibleInTree())
        {
            GetViewport().SetInputAsHandled();
        }
    }
}

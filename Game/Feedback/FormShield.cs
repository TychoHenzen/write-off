using Godot;

namespace WriteOff.Game.Feedback;

/// <summary>
/// Covers the whole screen under the feedback form. While it shows, no click and no key reaches what is behind it, so
/// nothing can change the screen the form will give back.
/// </summary>
public partial class FormShield : Control
{
    // The controls on the shield get their input first, and the control itself stops clicks. Keys they leave end here.
    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsVisibleInTree())
        {
            GetViewport().SetInputAsHandled();
        }
    }
}

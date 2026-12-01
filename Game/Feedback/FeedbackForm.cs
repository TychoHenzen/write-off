using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Feedback;

/// <summary>
/// The feedback form. It pauses play while open, because the suit polls its keys every physics frame.
/// </summary>
public partial class FeedbackForm : CanvasLayer
{
    [Export]
    public Control Panel { get; set; } = null!;

    [Export]
    public TextEdit Entry { get; set; } = null!;

    [Export]
    public Button Send { get; set; } = null!;

    [Export]
    public Button Cancel { get; set; } = null!;

    [Export]
    public Label Status { get; set; } = null!;

    public override void _Ready()
    {
        Send.Pressed += OnSend;
        Cancel.Pressed += Close;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Panel.Visible || !@event.IsActionPressed(UiActions.SendFeedback))
        {
            return;
        }

        GetViewport().SetInputAsHandled();
        Open();
    }

    private void Open()
    {
        Entry.Text = string.Empty;
        Status.Text = string.Empty;
        Panel.Visible = true;
        GetTree().Paused = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Entry.GrabFocus();
    }

    private void OnSend()
    {
        if (string.IsNullOrWhiteSpace(Entry.Text))
        {
            Status.Text = "Write what happened first.";
            return;
        }

        Close();
    }

    private void Close()
    {
        Panel.Visible = false;
        GetTree().Paused = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
}

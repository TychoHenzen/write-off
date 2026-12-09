using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Feedback;

/// <summary>
/// The feedback form. It pauses play while open, as the suit polls its keys every frame, then restores what it found.
/// </summary>
public partial class FeedbackForm : CanvasLayer
{
    private FeedbackTunables? _tunables;
    private BreakingBay? _bay;
    private FeedbackCapture? _capture;
    private IGitHubCli? _gitHub;
    private (bool Paused, Control? Focus) _before;

    [Export]
    public Control Shield { get; set; } = null!;

    [Export]
    public TextEdit Entry { get; set; } = null!;

    [Export]
    public Button Send { get; set; } = null!;

    [Export]
    public Button Cancel { get; set; } = null!;

    [Export]
    public Label Status { get; set; } = null!;

    [Export]
    public SavedNotice Notice { get; set; } = null!;

    /// <summary>Sets where reports go, which bay a capture reads and what files a report as an issue.</summary>
    public void Configure(FeedbackTunables tunables, BreakingBay bay, IGitHubCli gitHub)
    {
        _tunables = tunables;
        _bay = bay;
        _gitHub = gitHub;
    }

    public override void _Ready()
    {
        Send.Pressed += OnSend;
        Cancel.Pressed += Close;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Shield.Visible || !@event.IsActionPressed(UiActions.SendFeedback))
        {
            return;
        }

        GetViewport().SetInputAsHandled();
        Open();
    }

    private void Open()
    {
        _capture = FeedbackCapture.Take(_bay!);
        _before = (GetTree().Paused, GetViewport().GuiGetFocusOwner());
        Entry.Text = string.Empty;
        Status.Text = string.Empty;
        Shield.Visible = true;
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

        var folder = FeedbackBundle.FolderOf(_capture!, _tunables!);
        var report = FeedbackBundle.ReportOf(Entry.Text, _capture!, _tunables!);
        var saved = FeedbackBundle.Save(report, _capture!, _tunables!);
        if (saved != Error.Ok)
        {
            Status.Text = $"Could not save to {folder}: {saved}";
            return;
        }

        Close();
        // Off the main thread, so play goes on while gh talks to GitHub.
        var filing = Task.Run(() => FeedbackIssue.File(report, folder, _gitHub!));
        Notice.Announce(folder, filing, _tunables!.NoticeSeconds);
    }

    private void Close()
    {
        Shield.Visible = false;
        GetTree().Paused = _before.Paused;
        Input.MouseMode = _before.Paused ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        _before.Focus?.GrabFocus();
    }
}

using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Feedback;

/// <summary>
/// The feedback form. Its shield pauses play while it is open, then gives back what it found.
/// </summary>
public partial class FeedbackForm : CanvasLayer
{
    private FeedbackTunables? _tunables;
    private BreakingBay? _bay;
    private FeedbackCapture? _capture;
    private IGitHubCli? _gitHub;

    [Export]
    public FormShield Shield { get; set; } = null!;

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

    /// <summary>What the form calls, before it is raised, to take the scene. The smoke run swaps in a witness.</summary>
    public Func<BreakingBay, FeedbackCapture> Capturing { get; set; } = FeedbackCapture.Take;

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
        Cancel.Pressed += Shield.Lower;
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
        _capture = Capturing(_bay!);
        Entry.Text = string.Empty;
        Status.Text = string.Empty;
        Shield.Raise();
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

        Shield.Lower();
        // Off the main thread, so play goes on while gh talks to GitHub.
        var filing = Task.Run(() => FeedbackIssue.File(report, folder, _gitHub!));
        Notice.Announce(folder, filing, _tunables!.NoticeSeconds);
    }
}

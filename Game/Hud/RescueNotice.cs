using Godot;

namespace WriteOff.Game.Hud;

/// <summary>
/// The notice that tells the player why the Tender took them in and what the rescue cost. It shows for some seconds
/// of play, and it is hidden while it has nothing to say, so its dark backing never shows empty. The suit's readouts
/// hide while the player is aboard the shuttle, but this notice does not, because the rescue comes there too. The
/// day's page covers it, so its time starts once the page is away.
/// </summary>
public partial class RescueNotice : Label
{
    // One timer for every notice, so a newer notice restarts it rather than being cleared by an older one's. Like the
    // rest of play it stops while the game is paused and runs fast when the clock does.
    private readonly Timer _clear = new() { OneShot = true };
    private double _seconds;

    /// <summary>The day's page, which is drawn over the notice.</summary>
    [Export]
    public PageScreen Page { get; set; } = null!;

    public override void _Ready()
    {
        AddChild(_clear);
        _clear.Timeout += Clear;
        Page.VisibilityChanged += Time;
    }

    /// <summary>Shows <paramref name="notice"/> for <paramref name="seconds"/> of play, then hides it.</summary>
    public void Announce(string notice, double seconds)
    {
        Text = notice;
        _seconds = seconds;
        Show();
        Time();
    }

    // Under the page the notice cannot be read, so no time passes for it until the page is away.
    private void Time()
    {
        if (Page.IsOpen)
        {
            _clear.Stop();
        }
        else if (Visible)
        {
            _clear.Start(_seconds);
        }
    }

    private void Clear()
    {
        Text = string.Empty;
        Hide();
    }
}

using Godot;

namespace WriteOff.Game.Hud;

/// <summary>
/// The notice that tells the player why the Tender took them in and what the rescue cost. It shows for some seconds
/// of play, and it is hidden while it has nothing to say, so its dark backing never shows empty. The suit's readouts
/// hide while the player is aboard the shuttle, but this notice does not, because the rescue comes there too.
/// </summary>
public partial class RescueNotice : Label
{
    // One timer for every notice, so a newer notice restarts it rather than being cleared by an older one's. Like the
    // rest of play it stops while the game is paused and runs fast when the clock does.
    private readonly Timer _clear = new() { OneShot = true };

    public override void _Ready()
    {
        AddChild(_clear);
        _clear.Timeout += Clear;
    }

    /// <summary>Shows <paramref name="notice"/> for <paramref name="seconds"/> of play, then hides it.</summary>
    public void Announce(string notice, double seconds)
    {
        Text = notice;
        Show();
        _clear.Start(seconds);
    }

    private void Clear()
    {
        Text = string.Empty;
        Hide();
    }
}

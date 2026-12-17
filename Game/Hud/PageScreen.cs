using Godot;

namespace WriteOff.Game.Hud;
/// <summary>
/// A page of text over the middle of the screen: the night screen, the dawn's price board and the Tender's call. It
/// stays up until the player closes it, and it is hidden while it has nothing to say, so its dark backing never shows
/// empty.
/// </summary>
public partial class PageScreen : Label
{
    /// <summary>Whether a page is up.</summary>
    public bool IsOpen => Visible;

    /// <summary>Shows <paramref name="page"/> in place of the page up now, if any.</summary>
    public void Open(string page)
    {
        Text = page;
        Show();
    }

    /// <summary>Takes the page down.</summary>
    public void Close()
    {
        Text = string.Empty;
        Hide();
    }
}

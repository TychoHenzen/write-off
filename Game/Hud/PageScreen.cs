using Godot;

namespace WriteOff.Game.Hud;
/// <summary>
/// A page of text over the middle of the screen: the night screen, the dawn's price board and the Tender's call. A
/// page may have a headline, which has a label of its own, set large in an accent colour above the small body so it
/// reads before anything else. The page stays up until the player closes it, and it is hidden while it has nothing to
/// say, so its dark backing never shows empty.
/// Its backing is solid and it has a canvas layer of its own, so no HUD or cockpit readout runs through its text.
/// </summary>
public partial class PageScreen : PanelContainer
{
    /// <summary>The headline's label. It is hidden on a page without a headline.</summary>
    [Export]
    public Label Headline { get; set; } = null!;

    /// <summary>The news above the body. It is hidden on a page without any.</summary>
    [Export]
    public Label Notice { get; set; } = null!;

    /// <summary>The small lines below the headline.</summary>
    [Export]
    public Label Body { get; set; } = null!;

    /// <summary>Whether a page is up.</summary>
    public bool IsOpen => Visible;

    /// <summary>What the body says now.</summary>
    public string Text => Body.Text;

    /// <summary>Shows <paramref name="page"/> in place of the page up now, if any.</summary>
    public void Open(PageText page)
    {
        Headline.Text = page.Headline;
        Headline.Visible = page.Headline.Length > 0;
        Notice.Text = page.Notice;
        Notice.Visible = page.Notice.Length > 0;
        Body.Text = page.Body;
        Show();
    }

    /// <summary>Takes the page down.</summary>
    public void Close()
    {
        Headline.Text = string.Empty;
        Notice.Text = string.Empty;
        Body.Text = string.Empty;
        Hide();
    }
}

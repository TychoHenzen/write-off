using System;
using System.Linq;
using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;
/// <summary>
/// A page of text over the middle of the screen: the night screen, the dawn's price board and the Tender's pages. A
/// page may have a headline, set large in an accent colour above the small body so it reads first. It stays up until
/// the player closes it, hidden while it has nothing to say, and on a layer of its own, so no cockpit readout is drawn
/// over it.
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

    [Export]
    public HFlowContainer Actions { get; set; } = null!;

    /// <summary>Raised when the player activates a visible page control.</summary>
    public event Action<StringName>? ActionPressed;

    /// <summary>Whether a page is up.</summary>
    public bool IsOpen => Visible;

    /// <summary>What the body says now.</summary>
    public string Text => Body.Text;

    /// <summary>Shows <paramref name="page"/> in place of the page up now, if any.</summary>
    public void Open(PageText page)
    {
        InputOwnership.Open(nameof(PageScreen),
            page.Actions.Select(action => action.Action).Append(UiActions.EndDay)
                .Where(action => action != UiActions.ClosePage), mouse: true);
        Headline.Text = page.Headline;
        Headline.Visible = page.Headline.Length > 0;
        Notice.Text = page.Notice;
        Notice.Visible = page.Notice.Length > 0;
        Body.Text = page.Body;
        BuildActions(page);
        Show();
    }

    private void BuildActions(PageText page)
    {
        foreach (var child in Actions.GetChildren())
        {
            Actions.RemoveChild(child);
            child.QueueFree();
        }

        foreach (var action in page.Actions)
        {
            var button = new Button
            {
                Text = action.Label,
                Disabled = !action.Enabled,
                FocusMode = Control.FocusModeEnum.All,
                MouseFilter = Control.MouseFilterEnum.Stop,
            };
            button.Pressed += () => ActionPressed?.Invoke(action.Action);
            Actions.AddChild(button);
        }
    }

    /// <summary>Takes the page down.</summary>
    public void Close()
    {
        if (Visible)
        {
            InputOwnership.Close(nameof(PageScreen));
        }

        Headline.Text = string.Empty;
        Notice.Text = string.Empty;
        Body.Text = string.Empty;
        Hide();
    }
}

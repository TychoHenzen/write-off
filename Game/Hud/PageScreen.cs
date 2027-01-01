using System;
using System.Linq;
using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;
/// <summary>
/// A station page over the middle of the screen: the night screen, the dawn's price board and the Tender's pages. A
/// page may show structured station cards or a small body, with an optional headline above them. It stays up until the
/// player closes it, hidden while it has nothing to say, and on its own layer so no cockpit readout is drawn over it.
/// </summary>
public partial class PageScreen : PanelContainer
{
    /// <summary>The headline's label. It is hidden on a page without a headline.</summary>
    [Export]
    public Label Headline { get; set; } = null!;

    /// <summary>The news above the body. It is hidden on a page without any.</summary>
    [Export]
    public Label Notice { get; set; } = null!;

    /// <summary>The fallback small lines below the headline, hidden when cards are present.</summary>
    [Export]
    public Label Body { get; set; } = null!;

    [Export]
    public HFlowContainer Actions { get; set; } = null!;

    [Export]
    public GridContainer Cards { get; set; } = null!;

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
            page.Actions.Where(action => action.Enabled).Select(action => action.Action).Append(UiActions.EndDay)
                .Where(action => action != UiActions.ClosePage), mouse: true);
        Headline.Text = page.Headline;
        Headline.Visible = page.Headline.Length > 0;
        Notice.Text = page.Notice;
        Notice.Visible = page.Notice.Length > 0;
        Body.Text = page.Body;
        Body.Visible = page.Cards.Count == 0;
        BuildCards(page);
        BuildActions(page);
        Show();
    }

    private void BuildCards(PageText page)
    {
        foreach (var child in Cards.GetChildren())
        {
            Cards.RemoveChild(child);
            child.QueueFree();
        }

        Cards.Visible = page.Cards.Count > 0;
        foreach (var card in page.Cards)
        {
            Cards.AddChild(PageCardPanel.Of(card));
        }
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
        Body.Visible = true;
        foreach (var child in Cards.GetChildren())
        {
            Cards.RemoveChild(child);
            child.QueueFree();
        }

        Cards.Hide();
        Hide();
    }
}

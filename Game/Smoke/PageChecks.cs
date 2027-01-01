using System.Linq;
using Godot;
using WriteOff.Game.Hud;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>What the checks of the day's pages share: the night screen's headline, and pages without one.</summary>
public static class PageChecks
{
    // The headline is at least this many times the size of the lines of the page, and this far above them, in pixels.
    private const int Times = 3;
    private const float Space = 20;

    /// <summary>
    /// Checks that the open night screen shows its runway as a headline of its own: in the window, far larger than the
    /// small lines below it, in another colour, apart from them by a gap, and not repeated among them.
    /// </summary>
    public static void ExpectHeadline(PageScreen page)
    {
        var (headline, body) = (page.Headline, page.Body);
        ExpectEqual(headline.Visible, true, "whether the night screen has a headline");
        ExpectEqual(headline.Text.StartsWith("Runway: "), true, $"the runway on the night screen {headline.Text}");
        ExpectEqual(body.Text.Contains("Runway"), false, "whether the runway is repeated among the small lines");
        var (large, small) = (headline.GetThemeFontSize("font_size"), body.GetThemeFontSize("font_size"));
        ExpectEqual(large >= Times * small, true, $"whether the headline's size {large} is {Times} times {small}");
        ExpectEqual(headline.GetLineHeight() >= Times * body.GetLineHeight(), true, "whether its line is the taller");
        var (accent, plain) = (headline.GetThemeColor("font_color"), body.GetThemeColor("font_color"));
        ExpectEqual(accent != plain, true, $"whether the headline's colour {accent} is not the body's {plain}");
        Control content = page.Cards.Visible ? page.Cards : body;
        var gap = content.GetGlobalRect().Position.Y - headline.GetGlobalRect().End.Y;
        ExpectAbove(gap, Space, "the gap below the headline");
        var window = page.GetViewport().GetVisibleRect();
        ExpectEqual(window.Encloses(headline.GetGlobalRect()), true, "whether the headline is inside the window");
    }

    /// <summary>Checks that the open page, the dawn's or the Tender's, has no headline.</summary>
    public static void ExpectNoHeadline(PageScreen page, string what) =>
        ExpectEqual(page.Headline.Visible, false, $"whether {what} has a headline");

    public static void ExpectFits(PageScreen page)
    {
        var window = page.GetViewport().GetVisibleRect();
        ExpectEqual(window.Encloses(page.GetGlobalRect()), true,
            $"whether page {page.GetGlobalRect()} is inside the window {window}");
        if (page.Body.Visible)
        {
            ExpectEqual(page.Body.GetLineCount(), page.Text.Split('\n').Length, $"the lines drawn of {page.Text}");
        }
        foreach (var card in page.Cards.GetChildren().OfType<Control>())
        {
            var heading = ((VBoxContainer)card.GetChild(0)).GetChild<Label>(0).Text;
            var detail = ((VBoxContainer)card.GetChild(0)).GetChild<Label>(1);
            ExpectEqual(window.Encloses(card.GetGlobalRect()), true,
                $"whether {heading} card {card.GetGlobalRect()} with {detail.GetLineCount()} lines of " +
                $"{detail.Text.Length} characters at {detail.GetGlobalRect()} fits in {window}");
        }
    }
}

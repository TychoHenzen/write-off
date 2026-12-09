using System.Linq;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="FeedbackSmoke"/>: where the saved notice is drawn. It sits at the bottom of the screen, below
/// the ship's inspection lines, and beside every help line that reaches down to it.
/// </summary>
public static class NoticePlacement
{
    // How far above the screen's bottom edge the notice may end and still be at the bottom.
    private const float BottomGap = 20;

    public static void Expect(BreakingBay bay)
    {
        var notice = bay.Feedback.Notice.GetGlobalRect();
        var screen = bay.GetViewport().GetVisibleRect();
        SmokeChecks.ExpectBelow(screen.End.Y - notice.End.Y, BottomGap, "the gap under the notice");
        SmokeChecks.ExpectBelow(notice.End.X, screen.End.X, "the notice's right edge");
        SmokeChecks.ExpectAbove(notice.Position.Y, bay.Hud.Inspection.GetGlobalRect().End.Y, "the notice's top");
        var reach = HelpReach(bay.Hud.Help, notice.Position.Y);
        SmokeChecks.ExpectAbove(notice.Position.X, reach, "the notice's left edge");
    }

    // The right end of the longest help line that reaches below a height. The help fills its box from the bottom up.
    private static float HelpReach(Label help, float height)
    {
        var font = help.GetThemeFont("font");
        var size = help.GetThemeFontSize("font_size");
        var lines = help.Text.Split('\n');
        var lineHeight = font.GetHeight(size) + help.GetThemeConstant("line_spacing");
        var bottom = help.GetGlobalRect().End.Y;
        var beside = lines.Where((_, index) => bottom - ((lines.Length - 1 - index) * lineHeight) > height);
        return help.GlobalPosition.X + beside.Max(line => font.GetStringSize(line, fontSize: size).X);
    }
}

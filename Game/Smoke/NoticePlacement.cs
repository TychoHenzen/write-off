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
        SmokeChecks.ExpectEqual(bay.Hud.Help.Visible, false, "whether the controls sheet stays off the notice");
    }
}

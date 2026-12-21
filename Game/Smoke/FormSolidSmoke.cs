using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the open feedback form sits on a solid background: the panel under its prompt, status line
/// and buttons and the box the player types in draw a fully opaque colour, so nothing behind the form shows through
/// them. The saved notice keeps its own half-transparent look.
/// </summary>
public partial class FormSolidSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        await SmokeChecks.Tap(GetTree(), UiActions.SendFeedback);
        SmokeChecks.ExpectEqual(Bay.Feedback.Shield.Visible, true, "whether the form is open");

        var panel = (PanelContainer)Bay.Feedback.Shield.GetNode("Panel");
        ExpectSolid(panel.GetThemeStylebox("panel"), "the form's panel");
        ExpectSolid(Bay.Feedback.Entry.GetThemeStylebox("normal"), "the text box");

        var notice = (StyleBoxFlat)Bay.Feedback.Notice.GetThemeStylebox("normal");
        SmokeChecks.ExpectEqual(notice.BgColor.A, 0.75f, "the opacity of the saved notice's background");
        SmokeChecks.Pass(this);
    }

    private static void ExpectSolid(StyleBox style, string what)
    {
        var flat = style as StyleBoxFlat;
        SmokeChecks.ExpectEqual(flat is not null, true, $"whether {what} has a flat style of its own");
        SmokeChecks.ExpectEqual(flat!.DrawCenter, true, $"whether {what} fills its middle");
        SmokeChecks.ExpectEqual(flat.BgColor.A, 1f, $"the opacity of {what}");
    }
}

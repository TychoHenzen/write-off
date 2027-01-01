using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the controls sheet stays out of the fresh view, opens on F1, groups every listed action,
/// and closes on F1 again.
/// </summary>
public partial class HelpPlacementSmoke : Node
{
    private static readonly Vector2I Window = new(1280, 720);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree, Window);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var hud = Bay.Hud;
        var help = hud.Help;
        var text = $"{hud.Readouts.HelpPrimary.Text}\n{hud.Readouts.HelpSecondary.Text}";
        ExpectFreshReticle(hud);
        SmokeChecks.ExpectEqual(help.Visible, false, "whether the controls sheet is hidden at spawn");
        ExpectEveryActionListed(text);
        SmokeChecks.ExpectEqual(text.Contains("Suit movement"), true, "whether movement has a category");
        SmokeChecks.ExpectEqual(text.Contains("Tools\n"), true, "whether tools have a category");

        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, true, "whether F1 opens the controls sheet");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, false, "whether F1 closes the controls sheet");
        SmokeGui.SizeWindow(tree, new Vector2I(1920, 1080));
        await SmokeChecks.PhysicsFrames(tree, 2);
        ExpectFreshReticle(hud);
        SmokeChecks.Pass(this);
    }

    private static void ExpectFreshReticle(HudLayer hud)
    {
        var reticle = hud.GetNode<Label>("Crosshair");
        var bounds = reticle.GetGlobalRect();
        var screen = hud.GetViewport().GetVisibleRect();
        SmokeChecks.ExpectEqual(reticle.Visible, true, "the fresh reticle is visible");
        SmokeChecks.ExpectAbove(reticle.GetThemeFontSize("font_size"), 23, "the readable reticle size");
        SmokeChecks.ExpectAbove(reticle.GetThemeConstant("outline_size"), 3, "the contrasting reticle outline");
        SmokeChecks.ExpectEqual(reticle.GetThemeColor("font_color"), Colors.White, "the bright reticle face");
        SmokeChecks.ExpectEqual(reticle.GetThemeColor("font_outline_color"), Colors.Black, "the dark reticle outline");
        SmokeChecks.ExpectEqual(reticle.MouseFilter, Control.MouseFilterEnum.Ignore,
            "the reticle does not intercept input");
        SmokeChecks.ExpectBelow(bounds.GetCenter().DistanceTo(screen.GetCenter()), 1, "the centered aim");
        SmokeChecks.ExpectBelow(bounds.Size.Length(), 60, "the compact reticle bounds");
        SmokeChecks.ExpectEqual(hud.Help.Visible || hud.Supplies.Visible, false, "the fresh view has no open panel");
        foreach (var instrument in hud.Readouts.Persistent)
        {
            SmokeChecks.ExpectEqual(instrument.IsVisibleInTree(), true, $"the fresh {instrument.Name} instrument");
            SmokeChecks.ExpectEqual(screen.Encloses(instrument.GetGlobalRect()), true,
                $"{instrument.Name} is on screen");
            SmokeChecks.ExpectEqual(bounds.Intersects(instrument.GetGlobalRect()), false,
                $"the reticle leaves {instrument.Name} clear");
        }
    }

    // Every action the controls file lists, with its keys and its words, which is one line each.
    private static void ExpectEveryActionListed(string text)
    {
        foreach (var action in BayControls.Load().Listed)
        {
            var line = $"{InputBindings.Describe(action)}    {action.Label}";
            SmokeChecks.ExpectEqual(text.Contains(line), true, $"whether the help has the line \"{line}\"");
        }
    }
}

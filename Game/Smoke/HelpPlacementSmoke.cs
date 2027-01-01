using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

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
        var crosshair = hud.GetNode<Label>("Crosshair");
        var help = hud.Help;
        var text = $"{hud.Readouts.HelpPrimary.Text}\n{hud.Readouts.HelpSecondary.Text}";
        SmokeChecks.ExpectAbove(crosshair.GetThemeConstant("outline_size"), 0,
            "whether the reticle has a contrasting outline");
        SmokeChecks.ExpectEqual(help.Visible, false, "whether the controls sheet is hidden at spawn");
        ExpectEveryActionListed(text);
        SmokeChecks.ExpectEqual(text.Contains("Suit movement"), true, "whether movement has a category");
        SmokeChecks.ExpectEqual(text.Contains("Tools\n"), true, "whether tools have a category");

        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, true, "whether F1 opens the controls sheet");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, false, "whether F1 closes the controls sheet");
        SmokeChecks.Pass(this);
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

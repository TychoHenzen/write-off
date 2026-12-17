using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the controls help as a new player sees it: open when the game starts, a column down the left
/// side whose every line ends within the left third of a 1280 x 720 window, so none runs on to the crosshair, with
/// every listed action in it, clear of the speed readout, the ship's nameplate and the lines under it, and hidden by
/// F1 and shown again by the next press.
/// </summary>
public partial class HelpPlacementSmoke : Node
{
    // The window of the capture tool, in pixels, and the x its help may not reach: a third of the width, rounded up.
    private static readonly Vector2I Window = new(1280, 720);
    private const float ReachLimit = 427;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree, Window);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var help = Bay.Hud.Help;
        SmokeChecks.ExpectEqual(help.Visible, true, "whether the help is open when the game starts");
        ExpectEveryActionListed(help);
        ExpectLeftThird(help);
        ExpectClear(Bay.Hud);

        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, false, "whether the help is open after the help key");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(help.Visible, true, "whether the help is open after the help key again");
        SmokeChecks.Pass(this);
    }

    // Every action the controls file lists, with its keys and its words, which is one line each.
    private static void ExpectEveryActionListed(Label help)
    {
        var lines = help.Text.Split('\n');
        foreach (var action in BayControls.Load().Listed)
        {
            var line = $"{InputBindings.Describe(action)}    {action.Label}";
            SmokeChecks.ExpectEqual(lines.Contains(line), true, $"whether the help has the line \"{line}\"");
        }
    }

    // The box and the text of every line end short of the limit, in window pixels, and the label lays out one line for
    // each action, so none is wider than the box and none loses its key by wrapping.
    private void ExpectLeftThird(Label help)
    {
        SmokeChecks.ExpectEqual(help.GetLineCount(), help.Text.Split('\n').Length, "how many lines the help takes");
        var edge = ToPixels(help.GetGlobalRect().End.X);
        SmokeChecks.ExpectBelow(edge, ReachLimit, "the help box's right edge in pixels");
        var reach = HelpLines.Boxes(help).Max(box => ToPixels(box.End.X));
        SmokeChecks.ExpectBelow(reach, ReachLimit, "the end of the help's longest line in pixels");
    }

    // No line of the help's text runs into a readout at the top of the screen.
    private static void ExpectClear(HudLayer hud)
    {
        var boxes = HelpLines.Boxes(hud.Help).ToArray();
        foreach (var other in new Control[] { hud.Speed, hud.Nameplate, hud.Inspection })
        {
            var covered = boxes.Any(box => box.Intersects(other.GetGlobalRect()));
            SmokeChecks.ExpectEqual(covered, false, $"whether a help line covers {other.Name}");
        }
    }

    // The canvas is the project's base size, stretched to the window, so a canvas x is a pixel x times this.
    private float ToPixels(float canvasX) => canvasX * Window.X / Bay.GetViewport().GetVisibleRect().Size.X;
}

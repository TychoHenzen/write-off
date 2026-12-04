using System.Linq;
using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the precision cutter's slice line on port panel 1a, switching to the lance turns the mark a
/// hot orange.
/// </summary>
public partial class MarkModeSmoke : Node
{
    // Hot orange, as hue (a turn of the colour wheel), saturation and brightness: between red-orange and amber, and
    // strong and bright.
    private const float HueFrom = 0.03f;
    private const float HueTo = 0.12f;
    private const float Strong = 0.7f;
    private const float Bright = 0.8f;

    // The mark shader's parameter for the colour of the cut still to come.
    private static readonly StringName Colour = "color";

    // In the ship's frame: an eye inside the hull, and the inner face of the panel at its middle.
    private static readonly Vector3 Eye = new(-2.5f, 0.4f, -10);
    private static readonly Vector3 PanelFace = new(-3.7f, 0.4f, -10);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await BaySmoke.LookFrom(Bay, Eye, PanelFace);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection.Mode, CutterMode.Lance, "the cutter's mode");

        var marks = tree.GetNodesInGroup(Player.CutMark.Group).OfType<MeshInstance3D>()
            .Where(mark => mark.IsVisibleInTree())
            .ToList();
        SmokeChecks.ExpectEqual(marks.Count, 1, "the cut marks showing");
        var colour = ((ShaderMaterial)marks[0].GetActiveMaterial(0)).GetShaderParameter(Colour).AsColor();
        var orange = colour.H >= HueFrom && colour.H <= HueTo && colour.S > Strong && colour.V > Bright;
        SmokeChecks.ExpectEqual(orange, true, $"whether the lance's mark, {colour}, is hot orange");
        SmokeChecks.Pass(this);
    }
}

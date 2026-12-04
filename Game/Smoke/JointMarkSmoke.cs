using System.Linq;
using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the precision cutter out, the structure overlay off as the bay starts, and the crosshair on
/// the weld between ring 1's floor beam and the keel, one mark shows, and it sits on that weld.
/// </summary>
public partial class JointMarkSmoke : Node
{
    // How far the drawn mark may stray from the weld, in metres.
    private const float Slack = 0.02f;

    // In the ship's frame: an eye ahead of ring 1 and the weld it looks at.
    private static readonly Vector3 WeldEye = new(0, -2.6f, -14);
    private static readonly Vector3 KeelWeld = new(0, -3.4f, -12);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await BaySmoke.LookFrom(Bay, WeldEye, KeelWeld);
        BaySmoke.ExpectTarget(Bay, KeelWeld);

        var marks = tree.GetNodesInGroup(Player.CutMark.Group).OfType<VisualInstance3D>()
            .Where(mark => mark.IsVisibleInTree())
            .ToList();
        SmokeChecks.ExpectEqual(marks.Count, 1, "the cut marks showing");
        var drawn = (marks[0].GlobalTransform * marks[0].GetAabb()).Grow(Slack);
        SmokeChecks.ExpectEqual(drawn.HasPoint(Bay.Ship.ToGlobal(KeelWeld)), true, "whether the mark covers the weld");
        SmokeChecks.Pass(this);
    }
}

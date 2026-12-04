using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the precision cutter out and the crosshair on port panel 1a, clear of every joint, one mark
/// shows on the panel, drawn along the line the slice will run, from edge to edge.
/// </summary>
public partial class SliceLineSmoke : Node
{
    // How far the drawn mark may stray from the slice line's ends, in metres.
    private const float Slack = 0.02f;

    private static readonly PartId Panel = new("panel-port-1a");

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
        var line = Bay.Player.Tools.Hand.SliceLine;
        SmokeChecks.ExpectEqual(line is null, false, "whether the cutter has a slice line");

        var marks = tree.GetNodesInGroup(Player.CutMark.Group).OfType<VisualInstance3D>()
            .Where(mark => mark.IsVisibleInTree())
            .ToList();
        SmokeChecks.ExpectEqual(marks.Count, 1, "the cut marks showing");

        var body = Bay.Ship.Bodies.Of(Panel);
        var from = body.ToGlobal(line!.From.ToGodot());
        var to = body.ToGlobal(line.To.ToGodot());
        var drawn = marks[0].GlobalTransform * marks[0].GetAabb();
        var around = drawn.Grow(Slack);
        var reaches = around.HasPoint(from) && around.HasPoint(to);
        SmokeChecks.ExpectEqual(reaches, true, "whether the mark reaches both ends");
        var longest = drawn.Size[(int)drawn.GetLongestAxisIndex()];
        SmokeChecks.ExpectBelow(longest, from.DistanceTo(to) + Slack, "the mark's longest extent");
        SmokeChecks.Pass(this);
    }
}

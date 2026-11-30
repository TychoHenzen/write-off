using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the precision cutter slices port panel 1a top to bottom, halfway along its 4 m length. The half
/// that keeps the panel's two clips to ring 1 stays on the clamped ship. The other half floats off on a body of its
/// own and, with nothing to push it, stays where it was cut.
/// </summary>
public partial class SliceSmoke : Node
{
    // 2.98 m of cut at 2 s a metre with the precision cutter, with a few frames to spare.
    private const int SliceFrames = 365;
    private const int SettleFrames = 30;
    private const float AtRest = 0.01f;

    private static readonly PartId[] Halves = [new("panel-port-1a"), new("panel-port-1a-cut1")];

    // In the ship's frame: an eye inside the hull, and the inner face of the panel at its middle.
    private static readonly Vector3 Eye = new(-2.5f, 0.4f, -10);
    private static readonly Vector3 PanelFace = new(-3.7f, 0.4f, -10);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var parts = Bay.Ship.Graph.Parts.Count;
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await BaySmoke.LookFrom(Bay, Eye, PanelFace);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Job is SliceJob, true, "whether the cutter aims to slice");
        await SmokeChecks.Hold(tree, ToolControls.UseTool, SliceFrames);
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Parts.Count, parts + 1, "the part count after the slice");

        var bodies = Halves.Select(Bay.Ship.BodyOf).ToList();
        SmokeChecks.ExpectEqual(bodies.Count(body => body is StaticBody3D), 1, "the halves left on the clamped ship");
        var free = bodies.OfType<RigidBody3D>().ToList();
        SmokeChecks.ExpectEqual(free.Count, 1, "the halves floating free");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectBelow(free[0].LinearVelocity.Length(), AtRest, "the free half's speed");
        SmokeChecks.ExpectBelow(free[0].AngularVelocity.Length(), AtRest, "the free half's spin");
        SmokeChecks.Pass(this);
    }
}

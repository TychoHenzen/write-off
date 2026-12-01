using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: port hull plate 1, 900 kg, is cut free of its rings. It is over the grapple's cap, so holding
/// the use key on it for a second hooks nothing, and the plate does not move.
/// </summary>
public partial class GrappleCapSmoke : Node
{
    private const int HeldFrames = 60;
    private const float AtRest = 0.01f;

    private static readonly PartId Hull = new("hull-port-1");

    // In the ship's frame: an eye inside the hull, and the plate's inner face below the panels that cover the rest.
    private static readonly Vector3 Eye = new(-2, -1, -8);
    private static readonly Vector3 HullFace = new(-4.2f, -2.2f, -8);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Hull));
        var hull = (RigidBody3D)Bay.Ship.Bodies.Of(Hull);
        await SmokeChecks.Tap(tree, ToolControls.SelectGrapple);
        await BaySmoke.LookFrom(Bay, Eye, HullFace);
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, HeldFrames);

        var grapple = Bay.Player.Tools.Hand.Grapple;
        SmokeChecks.ExpectEqual(grapple.Sight?.Piece.Parts[0].Id, Hull, "the part in the grapple's sight");
        SmokeChecks.ExpectEqual(grapple.Sight?.Verdict, HookVerdict.TooHeavy, "the grapple's verdict on the plate");
        SmokeChecks.ExpectEqual(grapple.Tether is null, true, "whether the grapple holds nothing");
        SmokeChecks.ExpectBelow(hull.LinearVelocity.Length(), AtRest, "the hull plate's speed");
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.Pass(this);
    }
}

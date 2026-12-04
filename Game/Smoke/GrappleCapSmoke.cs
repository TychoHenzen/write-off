using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: port hull plate 1, still bolted to ring post ring1-port, is cut free of everything else. At
/// 1220 kg the piece is over the grapple's cap, so a second on the use key, with a notch of the reel, hooks nothing and
/// the piece stays at rest. Aimed at the keel, the grapple still reads that the jaws hold it.
/// </summary>
public partial class GrappleCapSmoke : Node
{
    private const float AtRest = 0.01f;

    private static readonly PartId Hull = new("hull-port-1");
    private static readonly PartId Post = new("ring1-port");

    // In the ship's frame: an eye outboard of the hull plate and a point on its outer face, then an eye beside the keel
    // under the deck and a point on the keel's port face.
    private static readonly Vector3 HullEye = new(-8, -1, -8);
    private static readonly Vector3 HullFace = new(-4.3f, -1, -8);
    private static readonly Vector3 KeelEye = new(-3, -4, -8);
    private static readonly Vector3 KeelFace = new(-0.6f, -4, -8);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private Grapple Grapple => Bay.Player.Tools.Hand.Grapple;

    // The tool panel's lines are the tool, then what the grapple can do, then the piece in sight.
    private string GrappleLine => Bay.Player.Tools.Readout.Split('\n')[1];

    public override async void _Ready()
    {
        CutThePairFree();
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectGrapple);
        await ExpectTooHeavy();
        await ExpectKeelHeld();
        SmokeChecks.Pass(this);
    }

    // Every joint of the plate and the post is cut, except the bolts between the two.
    private void CutThePairFree()
    {
        PartId[] pair = [Hull, Post];
        var joints = pair.SelectMany(Bay.Ship.Graph.JointsOf);
        BaySmoke.Sever(Bay, joints.Where(joint => !pair.Contains(joint.A) || !pair.Contains(joint.B)));
    }

    private async Task ExpectTooHeavy()
    {
        var piece = (RigidBody3D)Bay.Ship.Bodies.Of(Hull);
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Of(Post) == piece, true, "whether the post is on the plate's body");
        await BaySmoke.LookFrom(Bay, HullEye, HullFace);
        await BaySmoke.HoldAndReel(GetTree());

        SmokeChecks.ExpectEqual(Grapple.Sight?.Piece.Mass, 1220.0, "the mass in the grapple's sight, in kg");
        SmokeChecks.ExpectEqual(GrappleLine, "Too heavy: the grapple moves up to 1000 kg", "the grapple's line");
        SmokeChecks.ExpectEqual(Grapple.Tether is null, true, "whether the grapple holds nothing");
        SmokeChecks.ExpectBelow(piece.LinearVelocity.Length(), AtRest, "the heavy piece's speed");
        SmokeChecks.ExpectBelow(piece.AngularVelocity.Length(), AtRest, "the heavy piece's spin");
        Input.ActionRelease(ToolControls.UseTool);
    }

    private async Task ExpectKeelHeld()
    {
        await BaySmoke.LookFrom(Bay, KeelEye, KeelFace);

        SmokeChecks.ExpectEqual(Grapple.Sight?.Target.Part, Bay.Ship.Graph.Keel, "the part in the grapple's sight");
        SmokeChecks.ExpectEqual(GrappleLine, "Held by the beams", "the grapple's line, aimed at the keel");
    }
}

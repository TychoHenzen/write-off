using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: port hull plate 1, 900 kg, and roof plate 1, 1000 kg, are each cut free of their rings. A second
/// on the use key, with a notch of the reel, hooks the plate and draws it toward the player.
/// </summary>
public partial class GrapplePlateSmoke : Node
{
    // In metres. One notch draws either plate more than 0.1 m in the second. With nothing pulling, it stays put.
    private const float Drawn = 0.05f;

    private static readonly PartId Hull = new("hull-port-1");
    private static readonly PartId Roof = new("roof-1");

    // In the ship's frame: an eye outboard of the hull plate and a point on its outer face, then the same for the roof
    // plate from above.
    private static readonly Vector3 HullEye = new(-8, -1, -8);
    private static readonly Vector3 HullFace = new(-4.3f, -1, -8);
    private static readonly Vector3 RoofEye = new(0, 7.5f, -6);
    private static readonly Vector3 RoofFace = new(0, 4.3f, -8);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectGrapple);
        await ExpectDrawn(Hull, HullEye, HullFace);
        await ExpectDrawn(Roof, RoofEye, RoofFace);
        SmokeChecks.Pass(this);
    }

    private async Task ExpectDrawn(PartId part, Vector3 eye, Vector3 face)
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(part));
        var plate = (RigidBody3D)Bay.Ship.Bodies.Of(part);
        await BaySmoke.LookFrom(Bay, eye, face);
        var before = DistanceToPlayer(plate);
        await BaySmoke.HoldAndReel(GetTree());

        var hooked = Bay.Player.Tools.Hand.Grapple.Tether?.Part;
        SmokeChecks.ExpectEqual(hooked, part, "the part on the grapple");
        var drawn = before - DistanceToPlayer(plate);
        SmokeChecks.ExpectAbove(drawn, Drawn, $"how far {part.Value} was drawn toward the player, in metres");
        Input.ActionRelease(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
    }

    private float DistanceToPlayer(RigidBody3D plate) =>
        PieceBodies.CenterOf(plate).DistanceTo(Bay.Player.GlobalPosition);
}

using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the grapple out and its ray on the hauler's console, which two bolts still hold to the
/// deck, holding the use key for a second tears one bolt out and costs the console 20 points of condition. Two seconds
/// tear both out, the console drifts free on a body of its own, and the grapple hooks it.
/// </summary>
public partial class GrappleTearSmoke : Node
{
    private const int SecondFrames = 60;

    private static readonly PartId Console = new("console");

    // In the ship's frame: an eye in the aisle in front of the console and a point on its face.
    private static readonly Vector3 Eye = new(0, -1.8f, -6.5f);
    private static readonly Vector3 Face = new(0, -2.4f, -8.5f);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private int Bolts => Bay.Ship.Graph.JointsOf(Console).Count;

    private float Condition => (float)Bay.Ship.Graph.Part(Console).Condition;

    public override async void _Ready()
    {
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectGrapple);
        await BaySmoke.LookFrom(Bay, Eye, Face);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Grapple.Sight?.Target.Part, Console, "the part in sight");

        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(GetTree(), SecondFrames + 6);
        SmokeChecks.ExpectEqual(Bolts, 1, "the bolts still holding the console after a second");
        SmokeChecks.ExpectBelow(Mathf.Abs(Condition - 0.6f), 0.001f, "the console's condition less 0.6");

        await SmokeChecks.PhysicsFrames(GetTree(), SecondFrames);
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.ExpectEqual(Bolts, 0, "the bolts still holding the console after two seconds");
        SmokeChecks.ExpectBelow(Mathf.Abs(Condition - 0.4f), 0.001f, "the console's condition less 0.4");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Of(Console) is RigidBody3D, true, "whether the console floats free");
        SmokeChecks.Pass(this);
    }
}

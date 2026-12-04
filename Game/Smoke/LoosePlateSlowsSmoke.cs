using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: roof plate 2 is cut free and set drifting straight up toward the ceiling at 1 m/s. Five seconds
/// later it must rise slower than that, because the tractor beams push loose pieces back toward the centre.
/// </summary>
public partial class LoosePlateSlowsSmoke : Node
{
    // Five seconds of 1 m/s carry the plate 5 m up, well short of the ceiling 21.75 m above it.
    private const int DriftFrames = 300;
    private const float Slower = 0.9f;

    private static readonly PartId Roof = new("roof-2");
    private static readonly Vector3 Up = new(0, 1, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Roof));
        var plate = (RigidBody3D)Bay.Ship.Bodies.Of(Roof);
        await SmokeChecks.PhysicsFrames(tree, 2);
        plate.LinearVelocity = Up;
        await SmokeChecks.PhysicsFrames(tree, DriftFrames);
        SmokeChecks.ExpectBelow(plate.LinearVelocity.Y, Slower, "the freed roof plate's rising speed after 5 s");
        SmokeChecks.Pass(this);
    }
}

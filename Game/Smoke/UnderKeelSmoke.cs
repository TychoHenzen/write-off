using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the player flies the suit sideways across the space between the hauler's keel and the bay floor,
/// halfway down, and must come out on the far side, because nothing solid stands under the keel.
/// </summary>
public partial class UnderKeelSmoke : Node
{
    // Two and a half seconds of thrust carry the suit about 10.5 m from rest, so it ends near X = 5.5 when nothing
    // stops it.
    private const int ThrustFrames = 150;
    private const float FarSide = 3;

    // In the ship's frame the keel's underside is at Y = -4.6 and the floor at Y = -14.
    private static readonly Vector3 Start = new(-5, -9, 0);
    private static readonly Vector3 Across = new(5, -9, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await BaySmoke.LookFrom(Bay, Start, Across);
        await SmokeChecks.Hold(tree, "thrust_forward", ThrustFrames);
        var reached = Bay.Ship.ToLocal(Bay.Player.GlobalPosition);
        SmokeChecks.ExpectAbove(reached.X, FarSide, "the suit's X in the ship's frame after flying under the keel");
        SmokeChecks.Pass(this);
    }
}

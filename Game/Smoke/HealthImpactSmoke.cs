using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>Checks heavy and light loose-piece impacts on a stationary player in the real bay.</summary>
public partial class HealthImpactSmoke : Node
{
    private static readonly Vector3 Eye = new(-7, -1.5f, -3.5f);
    private static readonly Vector3 Bolt = new(-4.95f, -2.4f, -2.608333f);
    private static readonly PartId Plate = new("cargo3-hull-port-1");
    private static readonly PartId Cable = new("data-turn-in-quarters2");
    private readonly record struct Impact(
        double MassKg,
        float Speed,
        float Scale,
        float Distance);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        BaySmoke.StripSkin(Bay);
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        await BaySmoke.LookFrom(Bay, Eye, Bolt);
        BaySmoke.ExpectTarget(Bay, Bolt);
        await SmokeChecks.Hold(tree, ToolControls.UseTool, 95);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, Bolt), null, "the room bolt after the player cuts it");

        var piece = (RigidBody3D)Bay.Ship.Bodies.Of(Plate);
        Bay.Stores.Track(Bay.Stores.Today with { Stored = Bay.Stores.Today.Stored with { Health = 100 } });
        await Strike(tree, piece, new Impact(400, 1, 1, 2.5f));
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 90.0, "health after a 400 kg piece hits at 1 m/s");
        SmokeChecks.ExpectEqual(Bay.Hud.Impact.Text, "Impact: -10 health", "the heavy-piece impact cue");
        await CheckCableImpact(tree);
        SmokeChecks.Pass(this);
    }

    private async Task CheckCableImpact(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_bin_mixed_piece");
        await BaySmoke.LookFrom(Bay, new Vector3(30, 6, 45), new Vector3(30, 6, 55));
        var piece = (RigidBody3D)Bay.Ship.Bodies.Of(Cable);
        await SmokeChecks.Tap(tree, "dev_health_cable_impact");
        SmokeChecks.ExpectBelow(Mathf.Abs(piece.LinearVelocity.Length() - 6), 0.1f,
            "the cable's grapple-speed launch");
        var center = piece.GlobalTransform * piece.CenterOfMass;
        SmokeChecks.ExpectBelow(center.DistanceTo(Bay.Player.GlobalPosition), 3, "the cable's starting distance");
        await WaitForContact(tree, piece);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 90.0, "health after a 2.3 kg piece hits at 6 m/s");
        SmokeChecks.ExpectEqual(Bay.Hud.Impact.Text, "Light impact: no injury", "the light-piece impact cue");
    }

    private async Task WaitForContact(SceneTree tree, RigidBody3D piece)
    {
        for (var frame = 0; frame < 150 && !Bay.Player.ImpactSensor.GetOverlappingBodies().Contains(piece); frame++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
        }

        SmokeChecks.ExpectEqual(Bay.Player.ImpactSensor.GetOverlappingBodies().Contains(piece), true,
            "whether the cable reached the stationary player");
    }

    private async Task Strike(SceneTree tree, RigidBody3D piece, Impact impact)
    {
        var player = Bay.Player;
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Free.All.Contains(piece), true,
            "whether the plate is a free ship piece before impact");
        player.GlobalPosition = new Vector3(0, 0, 35);
        player.LookAt(player.GlobalPosition + Vector3.Back * 10);
        player.Velocity = Vector3.Zero;
        piece.Mass = (float)impact.MassKg;
        piece.Scale = Vector3.One * impact.Scale;
        piece.GravityScale = 0;
        var distance = impact.Distance;
        var center = player.GlobalPosition - player.GlobalBasis.Z * distance;
        piece.GlobalPosition = center - piece.GlobalBasis * piece.CenterOfMass;
        piece.LinearVelocity = player.GlobalBasis.Z * impact.Speed;
        piece.Sleeping = false;
        var reachedPlayer = false;
        for (var frame = 0; frame < 150; frame++)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
            reachedPlayer |= player.ImpactSensor.GetOverlappingBodies().Contains(piece);
        }
        SmokeChecks.ExpectEqual(reachedPlayer, true, "whether the piece reached the stationary player");
    }
}

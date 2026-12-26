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
        await Strike(tree, piece, 400, 1, 1);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 90.0, "health after a 400 kg piece hits at 1 m/s");
        await Strike(tree, piece, 2.3, 6, 0.08f);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 90.0, "health after a 2.3 kg piece hits at 6 m/s");
        SmokeChecks.Pass(this);
    }

    private async Task Strike(SceneTree tree, RigidBody3D piece, double mass, float speed, float scale)
    {
        var player = Bay.Player;
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Free.All.Contains(piece), true,
            "whether the plate is a free ship piece before impact");
        player.GlobalPosition = new Vector3(0, 0, 35);
        player.LookAt(player.GlobalPosition + Vector3.Back * 10);
        player.Velocity = Vector3.Zero;
        piece.Mass = (float)mass;
        piece.Scale = Vector3.One * scale;
        piece.GravityScale = 0;
        var distance = mass < 100 ? 0.4f : 2.5f;
        var center = player.GlobalPosition - player.GlobalBasis.Z * distance;
        piece.GlobalPosition = center - piece.GlobalBasis * piece.CenterOfMass;
        piece.LinearVelocity = player.GlobalBasis.Z * speed;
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

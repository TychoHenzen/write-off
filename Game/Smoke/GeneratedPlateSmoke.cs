using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay as the game starts it, holding the hauler of the seed in generator.json by the jaws: the
/// player holds the driver on each bolt of one port hull plate in turn. The plate stays on the clamped body until its
/// last bolt is out, then floats free, intact and at rest, while the jaws still hold the keel.
/// </summary>
public partial class GeneratedPlateSmoke : Node
{
    // 1.5 s with the driver on a bolt, at 60 physics frames a second, with a few frames to spare.
    private const int DriverFrames = 95;
    private const int SettleFrames = 30;
    private const float AtRest = 0.01f;

    // In metres: how far in front of a bolt the player's eye stands, on the port side of the hull and so within reach.
    private const float Standoff = 1.5f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>("generator.json");
        var title = ShipGenerator.Draft(tunables.Seed, tunables).Stats.TitleOfSeed(tunables.Seed);
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, title, "the HUD's title");
        var keel = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        SmokeChecks.ExpectEqual(keel is StaticBody3D, true, "the keel starts on the clamped body");

        BaySmoke.StripSkin(Bay);
        var plate = Bay.Ship.Graph.Parts.First(part => part.Id.Value.Contains("-hull-port-")).Id;
        var bolts = Bay.Ship.Graph.JointsOf(plate).Select(joint => joint.Position.ToGodot()).ToList();
        foreach (var bolt in bolts.SkipLast(1))
        {
            await Unbolt(bolt);
        }

        var held = Bay.Ship.Bodies.Of(plate) is StaticBody3D;
        SmokeChecks.ExpectEqual(held, true, "whether one bolt still holds the plate");
        await Unbolt(bolts[^1]);
        await ExpectFreed(plate);
        SmokeChecks.Pass(this);
    }

    private async Task Unbolt(Vector3 bolt)
    {
        await BaySmoke.LookFrom(Bay, bolt + (Vector3.Left * Standoff), bolt);
        BaySmoke.ExpectTarget(Bay, bolt);
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, DriverFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, bolt), null, $"the joint at {bolt} after the driver");
    }

    private async Task ExpectFreed(PartId plate)
    {
        var body = Bay.Ship.Bodies.Of(plate);
        SmokeChecks.ExpectEqual(body is RigidBody3D, true, "the plate has a rigid body once its last bolt is out");
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Part(plate).Slag, 0, "the slag the driver left");
        var keel = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        SmokeChecks.ExpectEqual(keel is StaticBody3D, true, "the keel is still on the clamped body");
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        var rigid = (RigidBody3D)body;
        SmokeChecks.ExpectBelow(rigid.LinearVelocity.Length(), AtRest, "the freed plate's speed");
        SmokeChecks.ExpectBelow(rigid.AngularVelocity.Length(), AtRest, "the freed plate's spin");
    }
}

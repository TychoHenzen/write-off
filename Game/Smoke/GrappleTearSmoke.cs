using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the grapple out and its ray on the powered console at 80% condition with one bolt left,
/// holding use for a second tears the bolt, costs the console 60 points including its surge, frees it and shows sparks.
/// </summary>
public partial class GrappleTearSmoke : Node
{
    private const int SecondFrames = 66;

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
        await TearPoweredConsole();
        await TearUnpluggedConsole();
        SmokeChecks.Pass(this);
    }

    private async Task TearPoweredConsole()
    {
        SetConsoleAtLastBolt();
        Bay.Ship.Apply(Computers.Plug(Bay.Ship.Graph, Console));
        await AimAtConsole();

        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(GetTree(), SecondFrames);
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.ExpectEqual(Bolts, 0, "the bolts still holding the console after a second");
        SmokeChecks.ExpectBelow(
            Mathf.Abs(Condition - 0.2f),
            0.001f,
            "the powered console's condition after tear and surge");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Of(Console) is RigidBody3D, true, "whether the console floats free");
        SmokeChecks.ExpectEqual(
            CutEffects.Of(Bay.Ship).GetChildren().OfType<SurgeSparks>().Count(),
            1,
            "the sparks of the console freed by the grapple");
    }

    private async Task TearUnpluggedConsole()
    {
        Bay.Berth.Dock("hauler.json");
        SetConsoleAtLastBolt();
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectGrapple);
        await AimAtConsole();

        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(GetTree(), SecondFrames);
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.ExpectEqual(Bolts, 0, "the bolts still holding the unplugged console after a second");
        SmokeChecks.ExpectBelow(
            Mathf.Abs(Condition - 0.6f),
            0.001f,
            "the unplugged console's condition after tear damage");
        SmokeChecks.ExpectEqual(
            CutEffects.Of(Bay.Ship).GetChildren().OfType<SurgeSparks>().Count(),
            0,
            "the sparks of the unplugged console freed by the grapple");
    }

    private async Task AimAtConsole()
    {
        await BaySmoke.LookFrom(Bay, Eye, Face);
        var target = Bay.Player.Tools.Hand.Grapple.Sight?.Target.Part;
        SmokeChecks.ExpectEqual(target, Console, "the console in sight");
    }

    private void SetConsoleAtLastBolt()
    {
        var graph = Bay.Ship.Graph;
        var parts = graph.Parts.Select(part => part.Id == Console ? part with { Condition = 0.8 } : part);
        Bay.Ship.Apply(new Knocked(new StructureGraph(graph.Keel, parts, graph.Joints), [Console]));
        while (Bolts > 1)
        {
            Bay.Ship.Apply(Severing.Sever(Bay.Ship.Graph, Bay.Ship.Graph.JointsOf(Console)[0].Id, 0));
        }
    }
}

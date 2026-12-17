using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of what a hard knock does in the real bay. The hauler docks with the console at 90% condition. The
/// wall panel panel-port-1a, cut free and thrown at the console at the grapple's 6 m/s, takes the console to 80% and
/// the panel itself to 90%, and the tool panel then reads the console's part value. In a second docking the console,
/// cut free and thrown at 6 m/s into the hull plate hull-port-1, drops to 74%, and the plate to 84%.
/// </summary>
public partial class KnockSmoke : Node
{
    // Two thirds of a second for the piece to cross the gap and hit, and a little longer to settle.
    private const int FlightFrames = 45;

    private static readonly PartId Console = new("console");
    private static readonly PartId Panel = new("panel-port-1a");
    private static readonly PartId Hull = new("hull-port-1");

    // In the ship's frame. The panel starts 2.2 m from the console's port face and flies to starboard, with its face
    // over the console's whole face and its lower edge just clear of the deck, so it hits square and stops. The console
    // starts 1.9 m from the hull plate and flies to port, below the wall panels clipped to the plate.
    private static readonly Vector3 PanelFrom = new(-3, -1.4f, -9);
    private static readonly Vector3 ConsoleFrom = new(-1.5f, -2, -9);
    private static readonly Vector3 Throw = new(6, 0, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await DockWithConsoleAt(0.9);
        await ThrowAndWait(Panel, PanelFrom, Throw);
        SmokeChecks.ExpectEqual(Percent(Panel), 90, "the thrown panel's condition, in percent");
        SmokeChecks.ExpectEqual(Percent(Console), 80, "the console's condition after the panel hit it, in percent");
        await ExpectConsoleLine("Part value 684 credits at 80% condition, scrap value 285 credits");

        await DockWithConsoleAt(0.9);
        await ThrowAndWait(Console, ConsoleFrom, -Throw);
        SmokeChecks.ExpectEqual(Percent(Hull), 84, "the hull plate's condition after the console hit it, in percent");
        SmokeChecks.ExpectEqual(Percent(Console), 74, "the thrown console's condition, in percent");
        await ExpectConsoleLine("Part value 633 credits at 74% condition, scrap value 285 credits");
        SmokeChecks.Pass(this);
    }

    private async Task DockWithConsoleAt(double condition)
    {
        var docking = Bay.Berth.Yard.HandBuilt("hauler.json");
        var worn = docking.Graph.Parts.Select(part => part.Id == Console ? part with { Condition = condition } : part);
        Bay.Berth.Arrive(docking with { Graph = new StructureGraph(docking.Graph.Keel, worn, docking.Graph.Joints) });
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
    }

    // Cuts the part free, sets its middle at a point of the ship's frame and its velocity in that frame, and waits for
    // it to cross and hit.
    private async Task ThrowAndWait(PartId part, Vector3 from, Vector3 velocity)
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(part));
        var body = (RigidBody3D)Bay.Ship.Bodies.Of(part);
        body.GlobalPosition += Bay.Ship.ToGlobal(from) - PieceBodies.CenterOf(body);
        body.LinearVelocity = Bay.Ship.GlobalBasis * velocity;
        await SmokeChecks.PhysicsFrames(GetTree(), FlightFrames);
    }

    private async Task ExpectConsoleLine(string line)
    {
        var console = Middle(Console);
        await BaySmoke.LookFrom(Bay, console + new Vector3(1.6f, 0.4f, -2), console);
        var shown = Bay.Player.Tools.Readout.Split('\n').Last();
        SmokeChecks.ExpectEqual(shown, line, "the tool panel's line on the console");
    }

    // Where the part is now, in the ship's frame: a free piece has moved on from where the graph put its parts.
    private Vector3 Middle(PartId part) => Bay.Ship.Bodies.Of(part) is RigidBody3D body
        ? PieceBodies.CenterIn(Bay.Ship, body)
        : Bay.Ship.Graph.Part(part).Shape.Centroid.ToGodot();

    private int Percent(PartId part) => (int)Math.Round(Bay.Ship.Graph.Part(part).Condition * 100);
}

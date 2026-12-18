using System.Linq;
using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Three input actions of the debug build that reach the states of the tear examples (#151) without a long run of
/// shots. <c>dev_tear_console</c> undoes the console's bolts but the last and tears the last one through
/// <see cref="Tearing"/>, with the damage the grapple's pull costs, and leaves the console where it hung.
/// <c>dev_bin_intact_electronics</c> and <c>dev_bin_torn_console_electronics</c> each empty the electronics bin,
/// strip a part of 60 kg of electronics on the bench, an untouched one and the torn console, and drop its electronics
/// into the bin, so its sign shows what each pays. They have no key, and <c>Data/controls.json</c> leaves them
/// out, so the help never lists them. A release export frees this node and never has the actions.
/// </summary>
public partial class TearDevKeys : Node
{
    private const string TearConsole = "dev_tear_console";
    private const string IntactElectronics = "dev_bin_intact_electronics";
    private const string TornElectronics = "dev_bin_torn_console_electronics";

    // ASSUMPTION: the capture tool docks the generated hauler of seed 1. Its console is the one at the bridge's front,
    // and no other console holds 60 kg of electronics. The log terminal of the reactor room holds as much and stands in
    // for an untouched console, because the console can only be torn or whole in one run.
    private static readonly PartId Console = new("bridge1-console-0");
    private static readonly PartId Terminal = new("reactor4-log-terminal-3");

    // Example E11 has the hauler arrive with the console at 80% condition. The ship of seed 1 wears it at 60%, so the
    // key sets it to what the example says before the first bolt, and the tear then leaves 60%.
    private const double ArrivalCondition = 0.8;

    // Beside the middle of the bench, by 2 m, so a console laid there does not lie in the components an earlier strip
    // left at the middle.
    private static readonly Vector3 Beside = new(0, 0, 2);

    private readonly GrappleTunables _grapple = DataFiles.Load<GrappleTunables>("grapple.json");
    private ElectronicsToBin? _bin;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    public override void _Ready()
    {
        if (!OS.IsDebugBuild())
        {
            QueueFree();
            return;
        }

        _bin = new ElectronicsToBin(Ship, Drops);
        DevKey.AddTo(this, TearConsole, TearOutConsole);
        DevKey.AddTo(this, IntactElectronics, () => _bin.Strip(Terminal, Vector3.Zero));
        DevKey.AddTo(this, TornElectronics, () => _bin.Strip(Console, Beside));
    }

    public override void _PhysicsProcess(double delta) => _bin?.Step();

    private void TearOutConsole()
    {
        if (!Ship.Shown || !Ship.Graph.Has(Console) || Ship.Graph.JointsOf(Console).Count == 0)
        {
            return;
        }

        var graph = Arrived(Ship.Graph);
        while (graph.JointsOf(Console).Count > 1)
        {
            var undone = Severing.Sever(graph, graph.JointsOf(Console)[0].Id, 0);
            Ship.Apply(undone);
            graph = undone.Graph;
        }

        Ship.Apply(Tearing.Tear(graph, Console, _grapple.TearCondition));
        var body = (RigidBody3D)Ship.Bodies.Of(Console);
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }

    // The ship with the console as the example has it on arrival, unless a tear has already marked it.
    private static StructureGraph Arrived(StructureGraph graph) => graph.Part(Console).TearDamage > 0
        ? graph
        : new StructureGraph(
            graph.Keel,
            graph.Parts.Select(part => part.Id == Console ? part with { Condition = ArrivalCondition } : part),
            graph.Joints);
}

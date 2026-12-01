using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Physics;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Stress;

/// <summary>
/// The physics stress test. It breaks the hauler into ever more free pieces, by halving every plate again and again,
/// kicks every piece awake, and prints a table row of frame times: first with every piece awake, then under the cap
/// in <c>Data/physics.json</c>. Run it headless at a fixed 60 fps, so each frame steps physics once, unthrottled:
/// <c>godot --headless --path . --fixed-fps 60 res://Game/Stress/PhysicsStress.tscn</c>.
/// </summary>
public partial class PhysicsStress : Node
{
    private const int Halvings = 7;
    private const int SettleFrames = 30;
    private const int SampleFrames = 120;
    private const ulong Seed = 11;

    private static readonly ActiveBodyBudget Uncapped = new(new PhysicsTunables { ActiveBodyCap = int.MaxValue });

    private readonly RandomNumberGenerator _random = new() { Seed = Seed };
    private ulong _begun;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ScriptClock Clock { get; set; } = null!;

    public override async void _Ready()
    {
        ProcessPhysicsPriority = int.MinValue;
        var capped = Bay.Budget.InForce;
        GD.Print("| Pieces | Awake | Median ms | p95 ms | Scripts ms "
            + "| Capped awake | Median ms | p95 ms | Scripts ms |");
        Breakup.Unbolt(Bay.Ship);
        for (var halving = 0; halving <= Halvings; halving++)
        {
            var all = await Measure(Uncapped);
            var cap = await Measure(capped);
            GD.Print(FormattableString.Invariant($"| {Bay.Ship.Bodies.Free.All.Count} | {all} | {cap} |"));
            Breakup.HalvePlates(Bay.Ship);
        }

        GetTree().Quit();
    }

    // Notes when the frame's scripts begin: this node runs first, and the C# await below resumes at the frame's end.
    public override void _PhysicsProcess(double delta) => _begun = Time.GetTicksUsec();

    // Kicks every piece awake under the budget, lets the frame time settle, then times a run of frames.
    private async Task<string> Measure(ActiveBodyBudget budget)
    {
        Bay.Budget.Configure(budget);
        var free = Bay.Ship.Bodies.Free;
        foreach (var body in free.All)
        {
            free.Wake(body);
            body.LinearVelocity = Direction();
            body.AngularVelocity = Direction();
        }

        var tree = GetTree();
        var times = new FrameTimes();
        var last = _begun;
        for (var frame = -SettleFrames; frame < SampleFrames; frame++)
        {
            await ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            if (frame >= 0)
            {
                times.Add((_begun - last) / 1000.0, (Clock.Done - _begun) / 1000.0);
            }

            last = _begun;
        }

        var awake = free.All.Count(body => !body.Sleeping);
        return FormattableString.Invariant($"{awake} | {times.Cells()}");
    }

    // A random direction, one metre (or one radian) a second long.
    private Vector3 Direction() =>
        new Vector3(_random.RandfRange(-1, 1), _random.RandfRange(-1, 1), _random.RandfRange(-1, 1)).Normalized();
}

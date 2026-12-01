using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Physics;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Stress;

/// <summary>
/// Times the bay's frames: one table row, first with every free piece kicked awake, then under the cap in
/// <c>Data/physics.json</c>. Run it headless at a fixed 60 fps, so each frame steps physics once, unthrottled.
/// </summary>
public partial class StressMeter : Node
{
    /// <summary>The table's header, which names the cells of each <see cref="Row"/>.</summary>
    public const string Header =
        "| Pieces | Awake | Median ms | p95 ms | Scripts ms | " +
        "Capped awake | Median ms | p95 ms | Scripts ms | In fields |";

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

    public StressMeter() => ProcessPhysicsPriority = int.MinValue;

    /// <summary>
    /// The next row of the table: the pieces, then each run's awake pieces and frame times, then the pieces in the drop
    /// points' fields after the capped run, which the drop points' scripts read each frame.
    /// </summary>
    public async Task<string> Row()
    {
        var capped = Bay.Budget.InForce;
        var all = await Measure(Uncapped);
        var cap = await Measure(capped);
        var caught = Bay.Drops.Caught().Count();
        return FormattableString.Invariant($"| {Bay.Ship.Bodies.Free.All.Count} | {all} | {cap} | {caught} |");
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

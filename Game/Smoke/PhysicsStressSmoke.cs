using System.Linq;
using Godot;
using WriteOff.Game.Stress;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that keeps the stress test running: one row of its table, after one halving. It checks the row's
/// shape and the pieces counted awake and in the fields, never the times, which depend on the machine.
/// </summary>
public partial class PhysicsStressSmoke : Node
{
    // 4 rings, 24 plates halved into 48, and 6 components.
    private const int Pieces = 58;

    [Export]
    public StressMeter Meter { get; set; } = null!;

    public override async void _Ready()
    {
        var ship = Meter.Bay.Ship;
        Breakup.Unbolt(ship);
        Breakup.HalvePlates(ship);
        var row = await Meter.Row();
        GD.Print(StressMeter.Header);
        GD.Print(row);

        SmokeChecks.ExpectEqual(row.StartsWith($"| {Pieces} | "), true, $"whether the row {row} counts the pieces");
        var awake = ship.Bodies.Free.All.Count(body => !body.Sleeping);
        SmokeChecks.ExpectEqual(ship.Bodies.Free.Awake.Count, awake, "the pieces the budget counts awake");
        DropSmoke.ExpectFieldBodies(Meter.Bay, "after the halving and the stress run");
        SmokeChecks.Pass(this);
    }
}

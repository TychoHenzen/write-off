using System;
using System.Globalization;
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

        ExpectCells(row);
        var awake = ship.Bodies.Free.All.Count(body => !body.Sleeping);
        SmokeChecks.ExpectEqual(ship.Bodies.Free.Awake.Count, awake, "the pieces the budget counts awake");
        DropSmoke.ExpectFieldBodies(Meter.Bay, "after the halving and the stress run");
        SmokeChecks.Pass(this);
    }

    // The row has a cell under each heading, opens with the pieces and closes with the pieces in the fields. The meter
    // counts the fields before this check resumes, and a piece may cross a field in between, so the count is held to
    // the pieces there are, not to a recount.
    private static void ExpectCells(string row)
    {
        var cells = Cells(row);
        var headings = Cells(StressMeter.Header);
        SmokeChecks.ExpectEqual(cells.Length, headings.Length, $"the cells of the row {row}");
        SmokeChecks.ExpectEqual(headings[^1], "In fields", "the last heading");
        SmokeChecks.ExpectEqual(cells[0], Pieces.ToString(CultureInfo.InvariantCulture), "the pieces the row counts");
        var counted = int.TryParse(cells[^1], NumberStyles.None, CultureInfo.InvariantCulture, out var inFields);
        SmokeChecks.ExpectEqual(counted && inFields <= Pieces, true, $"whether {cells[^1]} counts pieces in fields");
    }

    private static string[] Cells(string line) => line.Trim('|', ' ').Split('|', StringSplitOptions.TrimEntries);
}

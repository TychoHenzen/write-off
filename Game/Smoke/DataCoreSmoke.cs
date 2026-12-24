using System.Linq;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of a data core at the station. The core of the wreck lies on the workshop bench with its seal
/// unbroken, and the broker offers 400 credits for it. A press of the records key with the crosshair off the bench
/// reads nothing. Pressed on the bench, the key reads it, and the broker then offers 200 credits, and the core is up
/// for sale at that.
/// </summary>
public partial class DataCoreSmoke : Node
{
    // Half a second for the fields to draw the core in and the bench's sign to read it.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, "dev_core_on_bench");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        ExpectOffer("sealed. The broker offers 400 credits", 400);

        // A press with the crosshair off the bench reads nothing.
        Bay.Player.LookAt(Bay.Player.GlobalPosition + Vector3.Left);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, UiActions.ReadRecords);
        ExpectOffer("sealed. The broker offers 400 credits", 400);

        var bench = Bay.GetNode<Node3D>("Workshop").GlobalPosition;
        Bay.Player.GlobalPosition = bench + new Vector3(0, 0.6f, 2.0f);
        Bay.Player.LookAt(bench + new Vector3(0, -0.2f, 0));
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, UiActions.ReadRecords);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        ExpectOffer("read. The broker offers 200 credits", 200);
        SmokeChecks.Pass(this);
    }

    private void ExpectOffer(string line, double credits)
    {
        var report = Bay.Drops.Reports.OfType<WorkshopReport>().Single();
        var shown = report.Text.Contains(line);
        SmokeChecks.ExpectEqual(shown, true, $"whether the bench's sign {report.Text} reads {line}");
        var lot = ReportStock.Of(Bay.Drops.Reports).Single(each => each.Channel == BrokerTerms.Channel);
        SmokeChecks.ExpectEqual(lot.Offer, credits, "what the broker offers for the core up for sale");
    }
}

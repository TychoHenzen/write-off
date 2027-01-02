using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the shredder. Before the station builds one the bay shows no machine and its hopper takes
/// nothing. Once built, the machine stands beside the mixed chute, and the player switches it off and on with the use
/// key. Parts tipped into the hopper wait there through a night with the shredder off, and a night with it on sorts
/// them into bins graded B or C, never A.
/// </summary>
public partial class ShredderSmoke : Node
{
    // Half a second for the fields to draw the scrap in and the signs to read it.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private Node3D Machine => Bay.GetNode<Node3D>("Shredder");

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Machine.Visible, false, "whether the machine shows before it is built");
        var sign = Bay.Drops.GetNode<Node3D>("shredder_sign");
        SmokeChecks.ExpectEqual(sign.Visible, false, "whether the hopper's sign shows");

        await SmokeChecks.Tap(tree, "dev_shredder_built");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Machine.Visible, true, "whether the built machine shows");
        SmokeChecks.ExpectEqual(Hopper().Count, 0, "the pieces in an empty hopper");

        await Switch(tree);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.ShredderOn, false, "whether the shredder is on after the press");
        await Tip(tree);
        await Sleep(tree);
        SmokeChecks.ExpectEqual(Hopper().Count > 0, true, "whether the scrap waits through a night with it off");
        SmokeChecks.ExpectEqual(Graded().Count, 0, "the bins holding metal after a night with it off");

        await Switch(tree);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.ShredderOn, true, "whether the shredder is on after the second press");
        await Sleep(tree);
        ExpectSorted();
        SmokeChecks.Pass(this);
    }

    private List<BinReport> Graded() => [.. Bay.Drops.Reports.OfType<BinReport>().Where(bin => bin.Graded is not null)];

    private ShredderReport Hopper() => Bay.Drops.Reports.OfType<ShredderReport>().Single();

    // Stands at the machine's panel, aims at its body and presses use.
    private async Task Switch(SceneTree tree)
    {
        var body = Machine.GlobalPosition + new Vector3(3.8f, -1.2f, 0);
        Bay.Player.GlobalPosition = body;
        Bay.Player.LookAt(Machine.GlobalPosition + new Vector3(1.5f, -1.5f, 0));
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Hold(tree, ToolControls.UseTool, 2);
        await SmokeChecks.PhysicsFrames(tree, 2);
    }

    private async Task Tip(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_hopper_scrap");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames * 4);
        SmokeChecks.ExpectEqual(Hopper().Count > 0, true, "whether the hopper holds the tipped parts");
    }

    private async Task Sleep(SceneTree tree)
    {
        Bay.Stores.Sleep(0);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, WriteOff.Game.Common.UiActions.EndDay);
    }

    private void ExpectSorted()
    {
        SmokeChecks.ExpectEqual(Hopper().Count, 0, "the pieces left in the hopper after a night it runs");
        var graded = Graded();
        SmokeChecks.ExpectEqual(graded.Count > 0, true, "whether any bin holds the shredder's metal");
        SmokeChecks.ExpectEqual(graded.Any(bin => bin.Graded!.Value.Grade == Grade.A), false, "whether a bin is A");
    }
}

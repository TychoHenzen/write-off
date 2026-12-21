using System.Linq;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the debug input <c>dev_sort_stock</c> on the generated hauler the bay starts with. A plate of
/// the wreck lies in one bin, two parts of it lie on the parts rack, and the tank farm holds fluid, so every sign
/// reads real stock. Pressed again, it sorts more.
/// </summary>
public partial class DevStockSmoke : Node
{
    // Half a second for the fields to draw each piece in and the signs to read it.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Pieces(), 0, "the pieces in the bins and on the rack before the key");
        SmokeChecks.ExpectEqual(Fluids(), 0, "the fluids in the tank farm before the key");

        await SmokeChecks.Tap(tree, "dev_sort_stock");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bins(), 1, "the pieces in the bins after the key");
        SmokeChecks.ExpectEqual(Rack().Taken.Count, 2, "the parts on the rack");
        SmokeChecks.ExpectAbove(Fluids(), 0, "the fluids in the tank farm after the key");
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, true, "whether the jaws still hold the wreck");
        SmokeChecks.Pass(this);
    }

    private int Bins() => Bay.Drops.Reports.OfType<BinReport>().Sum(report => report.Count);

    private RackReport Rack() => DropSmoke.Report<RackReport>(Bay, "parts_rack");

    private int Pieces() => Bins() + Rack().Taken.Count;

    private float Fluids() => (float)DropSmoke.Report<TankReport>(Bay, "tank_farm").Contents.Sum(fluid => fluid.Mass);
}

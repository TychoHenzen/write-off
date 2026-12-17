using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of landing with a cut part still on its way to the cargo net: the glow, the trail and the part's
/// mesh all go, the sign says the net is empty, and the part is stored once, on the rack.
/// </summary>
public partial class FieldLandSmoke : Node
{
    // The part is this many frames into its flight of three seconds when the shuttle lands.
    private const int FlownFrames = 40;
    private const int SettleFrames = 3;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleNet Net { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var run = new FieldStripRun(Hangar, Net);
        var baseline = Net.Cargo.GetChildCount();
        var part = await run.Cut(tree, await run.Approach(tree));
        await PhysicsFrames(tree, FlownFrames);
        ExpectEqual(Net.Cargo.Load.Glows.Count(), 1, "the glows lit while the part is still on its way");
        ExpectEqual(Net.Cargo.Load.Arrived, 0, "the parts at rest in the net while the part is still on its way");

        await Tap(tree, UiActions.LaunchShuttle);
        await PhysicsFrames(tree, SettleFrames);
        ExpectEqual(Net.Cargo.Load.Meshes.Count(), 0, "the part meshes in the net once landed");
        ExpectEqual(Net.Cargo.Load.Glows.Count(), 0, "the glows lit once landed");
        ExpectEqual(Net.Cargo.GetChildCount(), baseline, "the nodes in the net once landed, against before the cut");
        ExpectEqual(Net.Cargo.Sign.Text, "Cargo net: empty", "what the sign on the net says once landed");
        ExpectEqual(Bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms), part.Mass, "the stock the net unloaded");
        StoredStockChecks.ExpectRackShows(Bay, part.Id);
        await StoredStockChecks.ExpectSoldOnce(tree, Bay);
        Pass(this);
    }
}

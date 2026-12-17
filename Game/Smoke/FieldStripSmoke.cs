using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the field strip: the ring's second wreck is too big to tow, so the beam refuses it. Holding the
/// strip control 100 m off it cuts its most valuable part off into the shuttle's cargo net. A cutting beam and a glow
/// run to the part while the cut does, the part flies from the hull into the net, and the net and its load are in the
/// cockpit window. Landing unloads the net into the station's store, which the signs over the bins and the rack show,
/// with the part as a crate on the rack's pallet, and counts the flight's fuel. The Tender buys the part once.
/// </summary>
public partial class FieldStripSmoke : Node
{
    // The cut takes 3 s of holding, which is 180 frames at 60 a second, and 20 frames are spare.
    private const int CutFrames = 200;
    private const int BurnFrames = 60;
    private const int SettleFrames = 3;

    // The size of the window the checks look through, in pixels.
    private static readonly Vector2I Window = new(1280, 720);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleNet Net { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree, Window);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var towable = Hangar.Ring.Bodies[0];
        var big = Hangar.Ring.Bodies[1];
        SmokeChecks.ExpectEqual(towable.Strip is null && big.Strip is not null, true, "which wreck is too big to tow");
        Hangar.Craft.Place(big.Middle + new Vector3(0, 20, 100), big.Middle, ShuttleState.Flying);

        await SmokeChecks.Tap(tree, UiActions.TowLock);
        var refusal = Notice();
        SmokeChecks.ExpectEqual(refusal.StartsWith("Too big to tow"), true, $"the beam's refusal {refusal}");
        SmokeChecks.ExpectEqual(Hangar.Craft.TowedMass, 0.0, "the mass in tow");
        var part = await Cut(tree, big);
        await FieldStripChecks.ExpectFlight(tree, Hangar.Craft, Net);
        var fuel = Bay.Stores.Today.Stored.FuelKg;
        await SmokeChecks.Hold(tree, "thrust_back", BurnFrames);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        ExpectUnloaded(part.Mass, fuel);
        StoredStockChecks.ExpectRackShows(Bay, part.Id);
        await StoredStockChecks.ExpectSoldOnce(tree, Bay);
        SmokeChecks.Pass(this);
    }

    private string Notice() => Hangar.Cockpit.Notice.Text;

    // Holds the strip control until a part is in the net, checking the beam half way, and gives the part.
    private async Task<StripPart> Cut(SceneTree tree, WreckBody wreck)
    {
        Input.ActionPress(UiActions.FieldStrip);
        await SmokeChecks.PhysicsFrames(tree, CutFrames / 2);
        var point = FieldStripChecks.ExpectCutting(Hangar.Craft, Net.Rig, wreck, Notice());
        await SmokeChecks.PhysicsFrames(tree, CutFrames / 2);
        Input.ActionRelease(UiActions.FieldStrip);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Net.Net.Held.Count, 1, "the parts in the net after one cut");
        var part = Net.Net.Held[0];
        SmokeChecks.ExpectEqual(wreck.GetNodeOrNull(part.Id) is null, true, $"whether {part.Id} is still on the wreck");
        SmokeChecks.ExpectAbove((float)Net.Net.Mass, 0, "the mass in the net");
        FieldStripChecks.ExpectHitPassesTheCutPart(wreck, point);
        return part;
    }

    private void ExpectUnloaded(double mass, double fuel)
    {
        SmokeChecks.ExpectEqual(Net.Net.Mass, 0.0, "the mass in the net once landed");
        SmokeChecks.ExpectEqual(Net.Cargo.Meshes.Count(), 0, "the part meshes in the net once landed");
        var stocked = Bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms);
        SmokeChecks.ExpectEqual(stocked, mass, "the stock the net unloaded");
        SmokeChecks.ExpectBelow((float)Bay.Stores.Today.Stored.FuelKg, (float)fuel, "the fuel left after the flight");
        SmokeChecks.ExpectEqual(Notice().StartsWith("Unloaded the net"), true, $"the notice of the landing {Notice()}");
        var signs = Bay.Drops.GetChildren().OfType<Label3D>().Select(sign => sign.Text);
        SmokeChecks.ExpectEqual(signs.Any(text => text.Contains("In store")), true, "whether a sign shows the stock");
    }
}

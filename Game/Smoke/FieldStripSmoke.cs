using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the field strip: the second ring wreck is too big to tow, and holding the strip control 100 m
/// off it cuts a part into the cargo net, seen as a beam, a part in flight with a glow and a trail, and a net with a
/// sign in the window. A lot of plates goes into the net as well, because no cut of this wreck brings one home. Landing
/// stocks the part on the rack and the plates in their bin, and the Tender buys both once.
/// </summary>
public partial class FieldStripSmoke : Node
{
    private const int BurnFrames = 60;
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
        var part = await run.Cut(tree, await run.Approach(tree));
        await FlightChecks.ExpectFlight(tree, Hangar.Craft, Net);
        NetChecks.ExpectNetShown(Hangar.Craft, Net);
        Net.Net.Load(StoredStockChecks.Plate);
        var fuel = Bay.Stores.Today.Stored.FuelKg;
        await Hold(tree, "thrust_back", BurnFrames);
        await Tap(tree, UiActions.LaunchShuttle);
        await PhysicsFrames(tree, SettleFrames);
        ExpectUnloaded(part.Mass + StoredStockChecks.Plate.Mass, fuel, run.Notice);
        StoredStockChecks.ExpectRackShows(Bay, part.Id);
        StoredStockChecks.ExpectBinShows(Bay);
        await StoredStockChecks.ExpectSoldOnce(tree, Bay);
        Pass(this);
    }

    private void ExpectUnloaded(double mass, double fuel, string notice)
    {
        ExpectEqual(Net.Net.Mass, 0.0, "the mass in the net once landed");
        ExpectEqual(Net.Cargo.Load.Meshes.Count(), 0, "the part meshes in the net once landed");
        ExpectEqual(Net.Cargo.Sign.Text, "Cargo net: empty", "what the sign on the net says once landed");
        var stocked = Bay.Stores.Today.Stock.Lots.Sum(lot => lot.Kilograms);
        ExpectEqual(stocked, mass, "the stock the net unloaded");
        ExpectBelow((float)Bay.Stores.Today.Stored.FuelKg, (float)fuel, "the fuel left after the flight");
        ExpectEqual(notice.StartsWith("Unloaded the net"), true, $"the notice of the landing {notice}");
        ExpectEqual(notice.EndsWith("1 plate to the bins"), true, $"the plates in the notice {notice}");
        var signs = Bay.Drops.GetChildren().OfType<Label3D>().Select(sign => sign.Text);
        ExpectEqual(signs.Any(text => text.Contains("In store")), true, "whether a sign shows the stock");
    }
}

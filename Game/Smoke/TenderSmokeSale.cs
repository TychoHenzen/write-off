using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderSmokeSale(BreakingBay bay, RigidBody3D benchPlate)
{
    private BreakingBay Bay { get; } = bay;
    private const int SettleFrames = 30;
    private const int DriftFrames = 180;

    public async Task SellStock(SceneTree tree, PageScreen page)
    {
        var late = ReleaseLatePlate();
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var proof = new TenderSaleProof(Bay, benchPlate);
        var sale = await proof.Prepare(tree, page);
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(late), false, "late plate outside sorting");
        await StationSmokeEvidence.Capture(tree, "tender-first-quote");
        Bay.Ship.Bodies.Free.Wake(late);
        late.LinearVelocity = Bay.Drops.GlobalBasis * new Vector3(0, -7, 0);
        await SmokeChecks.PhysicsFrames(tree, DriftFrames);
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(late), true, "late plate entered sorting");
        var stale = new TenderStaleProof(Bay);
        sale = stale.ReadLateStock(sale);
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        stale.ExpectRefreshed(sale, page);
        await StationSmokeEvidence.Capture(tree, "tender-refreshed-quote");
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        proof.ExpectResult(sale, Bay.Stores.Today.Credits - sale.Credits, page);
        await StationSmokeEvidence.Capture(tree, "tender-confirmed-sale");
    }

    private RigidBody3D ReleaseLatePlate()
    {
        var plate = new PartCutter(Bay.Ship).CutFree(part => part.Kind == PartKind.Plate &&
            part.Composition.MaxBy(entry => entry.Mass)!.MaterialId == "ferrous");
        SmokeChecks.ExpectEqual(plate is not null, true, "a ferrous plate can be cut loose before opening the quote");
        var above = DropSmoke.Center(Bay, "ferrous_bin") + Vector3.Up * 8;
        return DropSmoke.Place(Bay, plate!.Id, above);
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);
}

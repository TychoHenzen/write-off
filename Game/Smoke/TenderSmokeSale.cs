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

    public async Task SellStock(SceneTree tree, PageScreen page)
    {
        var late = ReleaseLatePlate();
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var proof = new TenderSaleProof(Bay, benchPlate);
        var sale = await proof.Prepare(tree, page);
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(late.Body), false, "late plate outside sorting");
        Bay.Ship.Bodies.Free.Wake(late.Body);
        DropSmoke.Place(Bay, late.Part, DropSmoke.Center(Bay, "ferrous_bin"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Contains(late.Body), true, "late plate entered sorting");
        var stale = new TenderStaleProof(Bay);
        sale = stale.ReadLateStock(sale);
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        stale.ExpectRefreshed(sale, page);
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        proof.ExpectResult(sale, Bay.Stores.Today.Credits - sale.Credits, page);
    }

    private sealed record LatePlate(PartId Part, RigidBody3D Body);

    private LatePlate ReleaseLatePlate()
    {
        var plate = new PartCutter(Bay.Ship).CutFree(part => part.Kind == PartKind.Plate &&
            part.Composition.MaxBy(entry => entry.Mass)!.MaterialId == "ferrous");
        SmokeChecks.ExpectEqual(plate is not null, true, "a ferrous plate can be cut loose before opening the quote");
        var body = DropSmoke.Place(Bay, plate!.Id, new Vector3(0, 0, -10));
        return new LatePlate(plate.Id, body);
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);
}

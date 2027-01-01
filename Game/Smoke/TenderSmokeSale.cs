using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

internal sealed class TenderSmokeSale(BreakingBay bay, RigidBody3D benchPlate)
{
    private BreakingBay Bay { get; } = bay;
    private const int SettleFrames = 30;

    public async Task SellStock(SceneTree tree, PageScreen page)
    {
        var proof = new TenderSaleProof(Bay, benchPlate);
        var sale = await proof.Prepare(tree, page);
        sale = proof.AddStockAfterQuote(sale);
        await SmokeGui.Click(tree, FindAction(page, "Sell stock"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        proof.ExpectResult(sale, Bay.Stores.Today.Credits - sale.Credits, page);
    }

    private static Button FindAction(PageScreen page, string label) =>
        page.Actions.GetChildren().OfType<Button>().Single(button => button.Text == label);
}

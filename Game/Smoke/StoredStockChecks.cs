using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the bay shows of the sorted stock in store: the parts rack's sign counts and names the stored part and holds a
/// crate for it on the pallet, and once the Tender buys the stock both are gone and a second sale finds nothing.
/// </summary>
public static class StoredStockChecks
{
    // The Tender calls two days after the day of the landing, and the objects take a few frames to follow the stock.
    private const int DaysToTender = 2;
    private const int SettleFrames = 3;

    /// <summary>Checks the rack's sign counts and names <paramref name="part"/>, and a crate stands for it.</summary>
    public static void ExpectRackShows(BreakingBay bay, string part)
    {
        var sign = RackSign(bay);
        ExpectEqual(sign.Contains("No parts"), false, $"whether the rack's sign says it is empty: {sign}");
        ExpectEqual(sign.Contains("In store: 1 part, "), true, $"whether the rack's sign counts the part: {sign}");
        ExpectEqual(sign.Contains(part), true, $"whether the rack's sign names {part}: {sign}");
        var rack = DataFiles.Load<SortingRules>("sorting.json").DropPoints.First(p => p.Kind == DropKind.PartsRack);
        var (centre, size) = (rack.Center.ToGodot(), rack.Size.ToGodot());
        var crate = Crates(bay).Single();
        var (offset, half) = ((crate.Position - centre).Abs(), size / 2);
        var inside = offset.X < half.X && offset.Y < half.Y && offset.Z < half.Z;
        ExpectEqual(inside, true, $"whether the crate {crate.Position} is in the rack's box");
        var bottom = crate.Position.Y - (((BoxMesh)crate.Mesh).Size.Y / 2);
        ExpectAbove(bottom, centre.Y - (size.Y / 2), "the crate's bottom against the rack's floor, in metres");
    }

    /// <summary>
    /// Steps out of the landed shuttle, where the keys of the day work, and passes the days to the Tender, which buys
    /// the stock once: the crates go, and a second sale pays nothing.
    /// </summary>
    public static async Task ExpectSoldOnce(SceneTree tree, BreakingBay bay)
    {
        await Tap(tree, UiActions.BoardShuttle);
        await StationChecks.EndDays(tree, DaysToTender);
        await Tap(tree, UiActions.OpenTender);
        var credits = bay.Stores.Today.Credits;
        await Tap(tree, UiActions.TenderSell);
        await PhysicsFrames(tree, SettleFrames);
        var paid = bay.Stores.Today.Credits;
        ExpectAbove((float)paid, (float)credits, "the credits after the Tender bought the stored part");
        ExpectEqual(Crates(bay).Count(), 0, "the crates on the rack once the stock is sold");
        ExpectEqual(RackSign(bay).Contains("No parts"), true, $"whether the rack's sign is empty: {RackSign(bay)}");
        await Tap(tree, UiActions.TenderSell);
        ExpectEqual(bay.Stores.Today.Credits, paid, "the credits after a second sale of the same stock");
    }

    private static string RackSign(BreakingBay bay) =>
        bay.Drops.GetChildren().OfType<Label3D>().First(sign => sign.Text.StartsWith("Parts rack")).Text;

    private static IEnumerable<MeshInstance3D> Crates(BreakingBay bay) =>
        bay.GetNode("StoredShelf").GetChildren().OfType<MeshInstance3D>()
            .Where(node => node.Name.ToString().StartsWith("parts_rack"));
}

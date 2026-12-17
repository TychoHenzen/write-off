using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the bay shows of the sorted stock in store: the parts rack's sign counts and names the stored part and holds a
/// crate for it on the pallet, a bin's sign counts a stored lot of plates and holds a slab for it, and once the Tender
/// buys the stock all of them are gone and a second sale finds nothing.
/// </summary>
public static class StoredStockChecks
{
    // The Tender calls two days after the day of the landing, and the objects take a few frames to follow the stock.
    private const int DaysToTender = 2;
    private const int SettleFrames = 3;

    // The net is loaded with this plate by hand: cutting the second ring wreck fills the 800 kg net with its 19 dearest
    // parts and no plate, so no cut brings a plate home.
    /// <summary>A lot of 300 kg of ferrous plates in grade A, as a cut would put it in the net.</summary>
    public static readonly StripPart Plate = new("smoke-plate", 300, 0, ReportStock.Graded("ferrous", Grade.A, 300));

    /// <summary>Checks the rack's sign counts and names <paramref name="part"/>, and a crate stands for it.</summary>
    public static void ExpectRackShows(BreakingBay bay, string part)
    {
        var rack = Point(point => point.Kind == DropKind.PartsRack);
        var sign = SignOf(bay, rack);
        ExpectEqual(sign.Contains("No parts"), false, $"whether the rack's sign says it is empty: {sign}");
        ExpectEqual(sign.Contains("In store: 1 part, "), true, $"whether the rack's sign counts the part: {sign}");
        ExpectEqual(sign.Contains(part), true, $"whether the rack's sign names {part}: {sign}");
        ExpectStoodIn(bay, rack);
    }

    /// <summary>Checks the sign of the bin that takes <see cref="Plate"/> counts it, and a slab lies in it.</summary>
    public static void ExpectBinShows(BreakingBay bay)
    {
        var bin = Point(point => ReportStock.ChannelOf(point) == Plate.Lot.Channel);
        var sign = SignOf(bay, bin);
        var counted = sign.Contains("In store: 300 kg, grade A");
        ExpectEqual(counted, true, $"whether the sign of {bin.Id} counts the plates: {sign}");
        ExpectStoodIn(bay, bin);
    }

    /// <summary>
    /// Steps out of the landed shuttle, where the keys of the day work, and passes the days to the Tender, which buys
    /// the stock once: the crates and slabs go, and a second sale pays nothing.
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
        ExpectEqual(bay.GetNode("StoredShelf").GetChildCount(), 0, "the crates and slabs once the stock is sold");
        var rack = SignOf(bay, Point(point => point.Kind == DropKind.PartsRack));
        ExpectEqual(rack.Contains("No parts"), true, $"whether the rack's sign is empty: {rack}");
        await Tap(tree, UiActions.TenderSell);
        ExpectEqual(bay.Stores.Today.Credits, paid, "the credits after a second sale of the same stock");
    }

    private static DropPoint Point(Func<DropPoint, bool> which) =>
        DataFiles.Load<SortingRules>("sorting.json").DropPoints.First(which);

    private static string SignOf(BreakingBay bay, DropPoint point) =>
        bay.Drops.GetChildren().OfType<Label3D>().First(sign => sign.Text.StartsWith(point.Title)).Text;

    private static IEnumerable<MeshInstance3D> Stored(BreakingBay bay, DropPoint point) =>
        bay.GetNode("StoredShelf").GetChildren().OfType<MeshInstance3D>()
            .Where(node => node.Name.ToString().StartsWith($"{point.Id}_stored"));

    // The one object in store at the point stands with its centre in the point's box and its underside above the floor.
    private static void ExpectStoodIn(BreakingBay bay, DropPoint point)
    {
        var objects = Stored(bay, point).ToList();
        ExpectEqual(objects.Count, 1, $"the objects in store at {point.Id}");
        var stored = objects[0];
        var (centre, size) = (point.Center.ToGodot(), point.Size.ToGodot());
        var (offset, half) = ((stored.Position - centre).Abs(), size / 2);
        var inside = offset.X < half.X && offset.Y < half.Y && offset.Z < half.Z;
        ExpectEqual(inside, true, $"whether {stored.Name} at {stored.Position} is in the box of {point.Id}");
        var bottom = stored.Position.Y - (((BoxMesh)stored.Mesh).Size.Y / 2);
        ExpectAbove(bottom, centre.Y - (size.Y / 2), $"the bottom of {stored.Name} against the floor of {point.Id}");
    }
}

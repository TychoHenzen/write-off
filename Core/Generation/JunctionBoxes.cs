using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Gives each room of a maker that hides its junction boxes one box, where the room's wiring meets, up against the roof
/// plate between two roof beams. A strip of ceiling trim, clipped to those beams, covers it from the room, and the
/// walls of the room hide no box. A room too short for the box between its beams, such as a small ship's drive room,
/// has none.
/// </summary>
internal static class JunctionBoxes
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        if (!MakerStyles.Named(plan.Stats.Maker).HidesJunctions)
        {
            return;
        }

        foreach (var bay in plan.AllRooms.Select(room => room.MiddleBay).Where(bay => Fits(plan, bay)))
        {
            AddBox(draft, plan, bay);
            AddTrim(draft, plan, bay);
        }
    }

    /// <summary>Whether the roof beams on either side of the bay stand far enough apart for a junction box.</summary>
    public static bool Fits(HullPlan plan, RoomBay bay) =>
        bay.Rings[1].Z - bay.Rings[0].Z - bay.Room.FrameSize >= plan.Tunables.Fittings.JunctionBox.Size.Z;

    /// <summary>The id of the junction box in the bay.</summary>
    public static string BoxId(RoomBay bay) => bay.Id("junction-box");

    /// <summary>The id of the strip of ceiling trim under the bay's junction box.</summary>
    public static string TrimId(RoomBay bay) => bay.Id("ceiling-trim");

    private static void AddBox(ShipDraft draft, HullPlan plan, RoomBay bay)
    {
        var (room, fitting) = (bay.Room, plan.Tunables.Fittings.JunctionBox);
        var (size, middle) = (fitting.Size, new Vector3(bay.Room.Across, 0, (bay.Rings[0].Z + bay.Rings[1].Z) / 2));
        var box = Box.Around(
        [
            middle + new Vector3(-size.X / 2, room.RoofTop - size.Y, -size.Z / 2),
            middle + new Vector3(size.X / 2, room.RoofTop, size.Z / 2),
        ]);
        var part = Stock.Part(PartKind.Component, BoxId(bay), box);
        draft.Add(part with { Materials = fitting.Materials, Look = "junction-box" });
        draft.Seam(JointKind.Bolt, Plating.RoofId(bay), BoxId(bay));
    }

    private static void AddTrim(ShipDraft draft, HullPlan plan, RoomBay bay)
    {
        var (half, bottom) = (plan.Tunables.Fittings.CeilingTrimWidth / 2, bay.Room.RoofBottom);
        var box = bay.Along(new(-half, bottom - plan.Thickness), new(half, bottom));
        draft.Add(Stock.Plate(plan, TrimId(bay), box));
        foreach (var ring in bay.Rings)
        {
            draft.Seam(JointKind.Clip, ring.Roof, TrimId(bay));
        }
    }
}

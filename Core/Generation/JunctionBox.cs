using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// One junction box hung from the roof plate between two beams, so that it reads as one once the trim is off: a body
/// in a colour of its own, a lid closing its underside that carries the stencil, and a stub of cable out of each side.
/// </summary>
internal static class JunctionBox
{
    /// <summary>The word stencilled on the lid, as a Meridian breaker has its own kind on it.</summary>
    public const string Label = "JUNCTION";

    /// <summary>The id of the lid under the bay's junction box.</summary>
    public static string LidId(RoomBay bay) => bay.Id("junction-lid");

    /// <summary>The id of the stub of cable out of the box's side that <paramref name="side"/> points to.</summary>
    public static string StubId(RoomBay bay, int side) => bay.Id($"junction-stub-{ShipSides.Name(side)}");

    public static void Add(ShipDraft draft, HullPlan plan, RoomBay bay)
    {
        var (room, fittings) = (bay.Room, plan.Tunables.Fittings);
        var (size, depth) = (fittings.JunctionBox.Size, fittings.JunctionLid.Depth);
        var middle = new Vector3(room.Across, 0, (bay.Rings[0].Z + bay.Rings[1].Z) / 2);
        var (top, bottom) = (room.RoofTop, room.RoofTop - size.Y);
        var body = Slice(middle, size, bottom + depth, top);
        var id = JunctionBoxes.BoxId(bay);
        draft.Add(Stock.Part(PartKind.Component, id, body) with
        {
            Materials = fittings.JunctionBox.Materials,
            Look = "junction-box",
        });
        draft.Seam(JointKind.Bolt, Plating.RoofId(bay), id);
        AddLid(draft, plan, bay, Slice(middle, size, bottom, bottom + depth));
        foreach (var side in ShipSides.Both)
        {
            var root = new Vector3(middle.X + (side * size.X / 2), body.Center.Y, middle.Z);
            AddStub(draft, plan, bay, side, root);
        }
    }

    // The box's footprint between two heights.
    private static Box Slice(Vector3 middle, Vector3 size, float low, float high) => Box.Around(
    [
        middle + new Vector3(-size.X / 2, low, -size.Z / 2),
        middle + new Vector3(size.X / 2, high, size.Z / 2),
    ]);

    // The stencil reads from below, flat on the lid in small letters, so the trim hides it with the box.
    private static void AddLid(ShipDraft draft, HullPlan plan, RoomBay bay, Box box)
    {
        var below = new Vector3(box.Center.X, box.Center.Y - (box.Size.Y / 2), box.Center.Z);
        draft.Add(Stock.Part(PartKind.Component, LidId(bay), box) with
        {
            Materials = plan.Tunables.Fittings.JunctionLid.Materials,
            Look = "junction-lid",
            Signs = [new PartSign(Label, below, SignFacing.Lid)],
        });
        draft.Seam(JointKind.Bolt, JunctionBoxes.BoxId(bay), LidId(bay));
    }

    private static void AddStub(ShipDraft draft, HullPlan plan, RoomBay bay, int side, Vector3 root)
    {
        var stub = plan.Tunables.Fittings.JunctionStub;
        var box = new Box(root + new Vector3(side * stub.Size.X / 2, 0, 0), stub.Size);
        draft.Add(Stock.Part(PartKind.Component, StubId(bay, side), box) with
        {
            Materials = stub.Materials,
            Look = "cable-power",
        });
        draft.Join(JointKind.Clip, JunctionBoxes.BoxId(bay), StubId(bay, side));
    }
}

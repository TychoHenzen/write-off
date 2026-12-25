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
        var footprint = new Footprint(new Vector3(room.Across, 0, (bay.Rings[0].Z + bay.Rings[1].Z) / 2), size);
        var (top, bottom) = (room.RoofTop, room.RoofTop - size.Y);
        var body = Between(footprint, bottom + depth, top);
        var id = JunctionBoxes.BoxId(bay);
        draft.Add(Stock.Part(PartKind.Component, id, body) with
        {
            Materials = fittings.JunctionBox.Materials,
            Look = "junction-box",
        });
        draft.Seam(JointKind.Bolt, Plating.RoofId(bay), id);
        var mount = new Mount(draft, plan, bay);
        AddLid(mount, Between(footprint, bottom, bottom + depth));
        foreach (var side in ShipSides.Both)
        {
            var root = new Vector3(footprint.Middle.X + (side * size.X / 2), body.Center.Y, footprint.Middle.Z);
            AddStub(mount, side, root);
        }
    }

    // The stencil reads from below, flat on the lid in small letters, so the trim hides it with the box.
    private static void AddLid(Mount mount, Box box)
    {
        var below = new Vector3(box.Center.X, box.Center.Y - (box.Size.Y / 2), box.Center.Z);
        mount.Draft.Add(Stock.Part(PartKind.Component, LidId(mount.Bay), box) with
        {
            Materials = mount.Plan.Tunables.Fittings.JunctionLid.Materials,
            Look = "junction-lid",
            Signs = [new PartSign(Label, below, SignFacing.Lid)],
        });
        mount.Draft.Seam(JointKind.Bolt, JunctionBoxes.BoxId(mount.Bay), LidId(mount.Bay));
    }

    private static void AddStub(Mount mount, int side, Vector3 root)
    {
        var (bay, stub) = (mount.Bay, mount.Plan.Tunables.Fittings.JunctionStub);
        var box = new Box(root + new Vector3(side * stub.Size.X / 2, 0, 0), stub.Size);
        mount.Draft.Add(Stock.Part(PartKind.Component, StubId(bay, side), box) with
        {
            Materials = stub.Materials,
            Look = "cable-power",
        });
        mount.Draft.Join(JointKind.Clip, JunctionBoxes.BoxId(bay), StubId(bay, side));
    }

    private static Box Between(Footprint footprint, float low, float high) => Box.Around(
    [
        footprint.Middle + new Vector3(-footprint.Size.X / 2, low, -footprint.Size.Z / 2),
        footprint.Middle + new Vector3(footprint.Size.X / 2, high, footprint.Size.Z / 2),
    ]);

    /// <summary>Where the box is being built: the draft, the plan and the bay it hangs in.</summary>
    private readonly record struct Mount(ShipDraft Draft, HullPlan Plan, RoomBay Bay);

    /// <summary>The box's middle on the roof line and its size, for cutting slices.</summary>
    private readonly record struct Footprint(Vector3 Middle, Vector3 Size);
}

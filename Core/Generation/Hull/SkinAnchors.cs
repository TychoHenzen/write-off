using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Holds the skin to the ship: a strut under each module, down to the skin's bottom.</summary>
internal static class SkinAnchors
{
    public static void Add(Skinning ctx, SkinRun run, IReadOnlyList<Band> bands)
    {
        foreach (var room in run.Rooms)
        {
            Strut(ctx, room, bands);
        }
    }

    // ASSUMPTION: a strut holds the skin's bottom to the keel, or to the ring's floor beam where a pod has no keel,
    // because a bolt on a plate of the shell would open the room's air when cut, and neither holds any. A spine module
    // uses its middle ring and a pod its first, where the pod's coolant pipe does not run.
    private static void Strut(Skinning ctx, Room room, IReadOnlyList<Band> bands)
    {
        var ring = room.Ring(room.OnSpine ? room.Shape.Bays / 2 : 0);
        var band = bands.First(each => each.From.Z <= ring.Z && ring.Z <= each.To.Z);
        var skin = band.From.Between(band.To, (ring.Z - band.From.Z) / (band.To.Z - band.From.Z));
        var low = skin.HeightOn(skin.FloorEdge(room.Across), room.Across);
        var high = room.OnSpine ? Cross.Of(room, ctx.Plan).Bottom : ctx.Plan.FloorBottom;
        var (size, id) = (ctx.Plan.Maker.FrameSize, $"{SkinParts.Prefix}{room.Id}-strut");
        var box = new Box(new Vector3(room.Across, (low + high) / 2, ring.Z), new Vector3(size, high - low, size));
        ctx.Draft.Add(Stock.Frame(ctx.Plan, id, box));
        ctx.Draft.Join(JointKind.Bolt, id, room.OnSpine ? Frames.Keel : ring.Floor);
        var at = new Vector3(room.Across, low, ring.Z);
        ctx.Draft.JoinAt(JointKind.Bolt, id, band.Slabs[skin.FloorEdge(room.Across)], at);
    }
}

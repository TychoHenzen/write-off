using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Hangs the stretches of a line that run under the deck as pipes below the floor beams, one to a module, end to end.
/// </summary>
internal static class Pipes
{
    /// <summary>How every pipe's look begins, before the network it carries.</summary>
    public const string LookPrefix = "pipe-";

    public static string Id(NetworkKind network, Room room) =>
        string.Concat(network.ToString().ToLowerInvariant(), "-pipe-", room.Id);

    public static void Add(ShipDraft draft, HullPlan plan, ShipLine line)
    {
        foreach (var run in line.Runs.Where(run => run.Place == RunPlace.UnderDeck).OrderBy(run => run.Module))
        {
            var stretch = new LineStretch(line.Network, plan.Rooms[run.Module]);
            draft.Add(Pipe(plan, stretch) with { Signs = Stencils.On(plan, stretch, run.Stencil) });
            Hang(draft, plan, stretch);
        }
    }

    private static PartDefinition Pipe(HullPlan plan, LineStretch stretch)
    {
        var (network, room) = (stretch.Network, stretch.Room);
        var line = plan.Tunables.Lines.For(network);
        var low = new Vector3(line.Offset - (line.Size / 2), plan.FloorBottom - line.Size, room.Start);
        var high = new Vector3(line.Offset + (line.Size / 2), plan.FloorBottom, room.End);
        var look = string.Concat(LookPrefix, network.ToString().ToLowerInvariant());
        var part = Stock.Run(line, Id(network, room), Box.Around([low, high]));
        return part with { Look = look };
    }

    // Clips the pipe under every floor beam of its room, and bolts it to the pipe of the room in front.
    private static void Hang(ShipDraft draft, HullPlan plan, LineStretch stretch)
    {
        var (network, room) = (stretch.Network, stretch.Room);
        var id = Id(network, room);
        foreach (var ring in room.Rings)
        {
            draft.Join(JointKind.Clip, ring.Floor, id);
        }

        if (room.Index > 0 && draft.Has(Id(network, plan.Rooms[room.Index - 1])))
        {
            draft.Join(JointKind.Bolt, Id(network, plan.Rooms[room.Index - 1]), id);
        }
    }
}

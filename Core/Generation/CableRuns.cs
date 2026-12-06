using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The cable along a room's wall, clipped to the posts it passes.</summary>
internal static class CableRuns
{
    public const string Wall = "cable";

    public static void Add(ShipDraft draft, CableStretch cable)
    {
        var room = cable.Line.Room;
        var gap = cable.TurnGap + cable.Cable.Size;
        var from = cable.FromFront ? room.Fore + gap : room.Fore;
        var to = cable.ToRear ? room.Aft - gap : room.Aft;
        var inner = cable.Side * (room.Inner - cable.Cable.Size);
        var box = cable.Block(new Vector2(inner, from), new Vector2(cable.Side * room.Inner, to));
        var id = cable.Id(Wall);
        var look = string.Concat("cable-", cable.Line.Network.ToString().ToLowerInvariant());
        draft.Add(Stock.Run(cable.Cable, id, box) with { Look = look });
        foreach (var ring in room.Rings)
        {
            draft.Join(JointKind.Clip, ring.Post(cable.Side), id);
        }
    }
}

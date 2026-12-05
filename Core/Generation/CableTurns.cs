using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// The pieces that take a cable from its wall to a doorway and through it: a turn inward at each end of the room, and
/// the length from one room's turn to the next one's.
/// </summary>
internal static class CableTurns
{
    private const string FrontTurn = "turn-in";
    private const string RearTurn = "turn-out";
    private const string Through = "through";

    /// <summary>The id of the turn that brings a cable in at a room's front.</summary>
    public static string FrontId(LineStretch line) => CableStretch.CableId(line, FrontTurn);

    /// <summary>Adds the turn at the room's front and the length that reaches back through the doorway.</summary>
    public static void Enter(ShipDraft draft, CableStretch cable)
    {
        var room = cable.Line.Room;
        var near = room.Fore + cable.TurnGap;
        Turn(draft, cable, new CableTurn(FrontTurn, room.Ring(0), near));
        var front = new LineStretch(cable.Line.Network, cable.Plan.Rooms[room.Index - 1]);
        var half = cable.Cable.Size / 2;
        var box = cable.Block(
            new Vector2(cable.DoorX - half, front.Room.Aft - cable.TurnGap),
            new Vector2(cable.DoorX + half, near));
        var id = cable.Id(Through);
        draft.Add(Stock.Run(cable.Cable, id, box) with { Look = Look(cable) });
        draft.Join(JointKind.Clip, CableStretch.CableId(front, RearTurn), id);
        draft.Join(JointKind.Clip, id, cable.Id(FrontTurn));
    }

    /// <summary>Adds the turn at the room's rear.</summary>
    public static void Leave(ShipDraft draft, CableStretch cable)
    {
        var room = cable.Line.Room;
        var near = room.Aft - cable.TurnGap - cable.Cable.Size;
        Turn(draft, cable, new CableTurn(RearTurn, room.Rings[^1], near));
    }

    private static void Turn(ShipDraft draft, CableStretch cable, CableTurn turn)
    {
        var door = cable.Side * ((cable.Plan.Tunables.Door.Width / 2) - cable.Cable.Size);
        var box = cable.Block(
            new Vector2(door, turn.From),
            new Vector2(cable.Side * cable.Line.Room.Inner, turn.From + cable.Cable.Size));
        var id = cable.Id(turn.Name);
        draft.Add(Stock.Run(cable.Cable, id, box) with { Look = Look(cable) });
        draft.Join(JointKind.Clip, turn.Ring.Post(cable.Side), id);
        draft.Join(JointKind.Clip, cable.Id(CableRuns.Wall), id);
    }

    private static string Look(CableStretch cable) =>
        string.Concat("cable-", cable.Line.Network.ToString().ToLowerInvariant());
}

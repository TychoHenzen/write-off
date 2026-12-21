using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Saves;

/// <summary>
/// Sets a rebuilt ship's loose pieces adrift where they floated. The ship is built with every part clamped, so the
/// pieces leave the clamped body, and the parts that left the bay, such as those the Tender bought, go with none.
/// </summary>
public static class PieceRestore
{
    public static void Apply(ShipView ship, SavedBay saved)
    {
        var clamped = ship.Bodies.Of(ship.Graph.Keel);
        foreach (var piece in saved.Pieces)
        {
            SetAdrift(ship, clamped, piece);
        }

        var kept = saved.Clamped.Concat(saved.Pieces.SelectMany(piece => piece.Parts)).ToHashSet();
        var gone = ship.Graph.Parts.Select(part => part.Id).Where(id => !kept.Contains(id)).ToList();
        if (gone.Count > 0)
        {
            ship.Discard([Lift(ship, clamped, gone)]);
        }
    }

    private static void SetAdrift(ShipView ship, CollisionObject3D clamped, SavedPiece piece)
    {
        var body = Lift(ship, clamped, piece.Parts);
        ship.Bodies.Settle(body, ship.Graph.PieceOf(piece.Parts[0]), new BodyState(default, default));
        BodySaves.Give(body, piece.Body);
        if (piece.Body.Asleep)
        {
            ship.Bodies.Free.Stop(body);
        }
    }

    // The parts move to a body of their own, and the joint markers between them go along.
    private static RigidBody3D Lift(ShipView ship, CollisionObject3D from, IReadOnlyList<PartId> parts)
    {
        var body = ship.Bodies.Lift(from, parts);
        ship.Overlay.Carry(parts.SelectMany(ship.Graph.JointsOf).Select(joint => joint.Id).Distinct(), body);
        return body;
    }
}

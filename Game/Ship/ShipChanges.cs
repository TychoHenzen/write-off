using System;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// What each kind of change does to the nodes that show the ship, down to the body of a split-off piece.
/// </summary>
public static class ShipChanges
{
    /// <summary>
    /// Shows <paramref name="change"/> on <paramref name="ship"/>, whose graph is already the one the change made.
    /// </summary>
    public static void Show(ShipView ship, ShipChange change)
    {
        if (change is Stripped stripped)
        {
            ComponentBodies.Replace(ship.Bodies, stripped, ship.Looks);
            return;
        }

        if (change is Knocked knocked)
        {
            Recarry(ship, knocked);
            return;
        }

        var touched = Touch(ship, change);
        if (change.Split is not PieceSplit split)
        {
            ship.Bodies.Resettle(touched, ship.Graph);
            return;
        }

        var piece = ship.Bodies.Divide(split, ship.Graph);
        ship.Overlay.Carry(split.Leaving.SelectMany(ship.Graph.JointsOf).Select(joint => joint.Id).Distinct(), piece);
    }

    // A knock changes no node. The free pieces that carry the worn parts take the pieces the graph now holds, which
    // the drop points read, and the clamped ship holds no piece.
    private static void Recarry(ShipView ship, Knocked knocked)
    {
        foreach (var part in knocked.Parts)
        {
            if (ship.Bodies.Of(part) is RigidBody3D body)
            {
                ship.Bodies.Free.Carry(body, ship.Graph.PieceOf(part));
            }
        }
    }

    // Shows what the change did to the nodes of the piece it was made on, and returns a part of that piece.
    private static PartId Touch(ShipView ship, ShipChange change) => change switch
    {
        Severance severance => Unmark(ship, severance),
        Sliced sliced => Reshape(ship, sliced),
        Drained drained => drained.Part,
        _ => throw new ArgumentOutOfRangeException(nameof(change), change, "Unknown kind of change."),
    };

    private static PartId Unmark(ShipView ship, Severance cut)
    {
        ship.Overlay.Unmark(cut.Severed.Id);
        CutFire.Light(ship, cut);
        return cut.Severed.A;
    }

    // The plate takes its new shape, and its offcut joins its body.
    private static PartId Reshape(ShipView ship, Sliced sliced)
    {
        var body = ship.Bodies.Of(sliced.Part);
        var part = ship.Graph.Part(sliced.Part);
        var offcut = ship.Graph.Part(sliced.Offcut);
        PartNodes.Reshape(body, part, ship.Looks.For(part));
        PartNodes.Add(body, offcut, ship.Looks.For(offcut));
        ship.Bodies.Put(offcut.Id, body);
        return sliced.Part;
    }
}

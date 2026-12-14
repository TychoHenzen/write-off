using System;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>Shows what a change did to the nodes of the ship it was made on.</summary>
public static class ShipChanges
{
    /// <summary>
    /// Shows what <paramref name="change"/> did to <paramref name="ship"/>, and returns a part of the piece it was
    /// made on.
    /// </summary>
    public static PartId Show(ShipView ship, ShipChange change, PartLooks looks) => change switch
    {
        Severance severance => Unmark(ship, severance.Severed),
        Sliced sliced => Reshape(ship, sliced, looks),
        Drained drained => drained.Part,
        _ => throw new ArgumentOutOfRangeException(nameof(change), change, "Unknown kind of change."),
    };

    private static PartId Unmark(ShipView ship, Joint severed)
    {
        ship.Overlay.Unmark(severed.Id);
        return severed.A;
    }

    private static PartId Reshape(ShipView ship, Sliced sliced, PartLooks looks)
    {
        ship.Bodies.Reshape(sliced, ship.Graph, looks);
        return sliced.Part;
    }
}

using System;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// What each kind of change does to the nodes that show the ship, before a split-off piece gets its body.
/// </summary>
public static class ShipChanges
{
    /// <summary>
    /// Shows what <paramref name="change"/> did to <paramref name="ship"/>, and returns a part of the piece it was made
    /// on.
    /// </summary>
    public static PartId Show(ShipView ship, ShipChange change) => change switch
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

    private static PartId Reshape(ShipView ship, Sliced sliced)
    {
        ship.Bodies.Reshape(sliced, ship.Graph, ship.Looks);
        return sliced.Part;
    }
}

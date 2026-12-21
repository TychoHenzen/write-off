using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>What a cut that blew a room out does to the suit.</summary>
public static class SuitShove
{
    /// <summary>A cut that blew a room out drives the suit away from it, when the suit floats near enough.</summary>
    public static void By(ShipChange change, ShipView ship, CharacterBody3D suit)
    {
        if (change is Severance { BlewOut: true } cut)
        {
            var shove = Blowout.Shove(cut, ship.ToLocal(suit.GlobalPosition).ToNumerics(), ship.Hazards);
            suit.Velocity += ship.GlobalBasis * shove.ToGodot();
        }
    }
}

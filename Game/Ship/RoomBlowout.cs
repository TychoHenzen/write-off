using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// What a cut that blew a room out does in the bay: the air rushes out of the hole in a jet, throws the pieces already
/// adrift in the room out through it, and tears off the plate of the room's shell and the crate before it, which fly
/// out too. The player's own shove is the tool belt's.
/// </summary>
public static class RoomBlowout
{
    /// <summary>
    /// Shows the blowout of <paramref name="cut"/>, which <paramref name="ship"/> has already applied.
    /// </summary>
    public static void Open(ShipView ship, Severance cut)
    {
        var hazards = ship.Hazards;
        var flung = cut.Split is { } split ? ship.Bodies.Of(split.Leaving[0]) as RigidBody3D : null;
        foreach (var body in ship.Bodies.Free.All.Where(body => body != flung).ToList())
        {
            var at = PieceBodies.CenterIn(ship, body).ToNumerics();
            Throw(ship, body, Blowout.Shove(cut, at, hazards), cut);
        }

        if (flung is not null)
        {
            Throw(ship, flung, Blowout.Flung(cut, hazards), cut);
        }

        foreach (var torn in Blowout.Tear(cut, hazards))
        {
            ship.Apply(torn.Cut);
            if (torn.Cut.Split is { } freed)
            {
                Throw(ship, (RigidBody3D)ship.Bodies.Of(freed.Leaving[0]), torn.Velocity, cut);
            }
        }

        BlowoutJet.Open(ship, cut);
    }

    // The velocity is in the ship's frame. A piece the air throws flies through the clutter of the room, such as a
    // cable along its wall, until it is clear of the room, which Flight sees to.
    private static void Throw(ShipView ship, RigidBody3D body, System.Numerics.Vector3 velocity, Severance cut)
    {
        if (velocity == System.Numerics.Vector3.Zero)
        {
            return;
        }

        ship.Bodies.Free.Wake(body);
        body.LinearVelocity += ship.GlobalBasis * velocity.ToGodot();
        Flight.Start(ship, body, cut);
    }
}

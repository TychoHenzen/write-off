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
public sealed class RoomBlowout
{
    private readonly ShipView _ship;
    private readonly Severance _cut;

    private RoomBlowout(ShipView ship, Severance cut)
    {
        _ship = ship;
        _cut = cut;
    }

    /// <summary>
    /// Shows the blowout of <paramref name="cut"/>, which <paramref name="ship"/> has already applied.
    /// </summary>
    public static void Open(ShipView ship, Severance cut)
    {
        var blowout = new RoomBlowout(ship, cut);
        blowout.ShoveWhatFloats();
        blowout.TearOut();
        BlowoutJet.Open(ship, cut);
    }

    // The pieces already adrift in the room, and the one the cut itself set loose.
    private void ShoveWhatFloats()
    {
        var flung = FlungByTheCut();
        foreach (var body in _ship.Bodies.Free.All.Where(body => body != flung).ToList())
        {
            var at = PieceBodies.CenterIn(_ship, body).ToNumerics();
            Throw(body, Blowout.Shove(_cut, at, _ship.Hazards));
        }

        if (flung is not null)
        {
            Throw(flung, Blowout.Flung(_cut, _ship.Hazards));
        }
    }

    // The plate of the room's shell and the crate before it, which the air tears loose.
    private void TearOut()
    {
        foreach (var torn in Blowout.Tear(_cut, _ship.Hazards))
        {
            _ship.Apply(torn.Cut);
            if (torn.Cut.Split is { } freed)
            {
                Throw((RigidBody3D)_ship.Bodies.Of(freed.Leaving[0]), torn.Velocity);
            }
        }
    }

    private RigidBody3D? FlungByTheCut() =>
        _cut.Split is { } split ? _ship.Bodies.Of(split.Leaving[0]) as RigidBody3D : null;

    // The velocity is in the ship's frame. A piece the air throws flies through the clutter of the room, such as a
    // cable along its wall, until it is clear of the room, which Flight sees to.
    private void Throw(RigidBody3D body, System.Numerics.Vector3 velocity)
    {
        if (velocity == System.Numerics.Vector3.Zero)
        {
            return;
        }

        _ship.Bodies.Free.Wake(body);
        body.LinearVelocity += _ship.GlobalBasis * velocity.ToGodot();
        Flight.Start(_ship, body, _cut);
    }
}

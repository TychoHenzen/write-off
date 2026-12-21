using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Wears the parts of the free pieces that hit something hard. Each physics tick it reads what the pieces touched in
/// the step that just ran, gives <see cref="Knocking"/> each hit, and shows the ship that results. The engine has
/// already slowed a piece by then, so a hit's speed is read from where each piece was going before the step, which
/// this node notes at the end of every tick for the awake pieces. A piece asleep is at rest, which a piece not noted
/// counts as, so the cost follows the awake pieces and not every piece in the bay.
/// </summary>
public partial class PieceKnocks : Node
{
    private readonly KnockTunables _tunables = DataFiles.Load<KnockTunables>("knocks.json");
    private readonly Dictionary<RigidBody3D, Vector3> _before = [];
    private PieceContacts _contacts = null!;

    // After the piece budget, which may stop a piece, and after the grapple's throw, so the velocity noted is the one
    // the next step starts with.
    public PieceKnocks() => ProcessPhysicsPriority = 3;

    public required ShipView Ship { get; init; }

    public override void _Ready() => _contacts = new PieceContacts(Ship);

    public override void _PhysicsProcess(double delta)
    {
        var free = Ship.Bodies.Free;
        var blows = _contacts.Begun(free.Awake).Where(Counts).Select(Strike).ToList();
        if (blows.Count > 0 && Knocking.Hit(Ship.Graph, blows, _tunables) is { } knocked)
        {
            Ship.Apply(knocked);
        }

        _before.Clear();
        free.Awake.ToList().ForEach(body => _before[body] = body.LinearVelocity);
    }

    // A touch with the bay's invisible fence is no hit. A touch of two awake pieces shows on both bodies and counts
    // from the one made first.
    private bool Counts(PieceContact touch) =>
        (touch.Other.CollisionLayer & PhysicsLayers.Solid) != 0 && !SeenFromOther(touch);

    private bool SeenFromOther(PieceContact touch) =>
        touch.Other is RigidBody3D other
        && other.GetInstanceId() < touch.Piece.GetInstanceId()
        && Ship.Bodies.Free.Awake.Contains(other);

    // ASSUMPTION: a body that is not a free piece, such as the clamped ship, the asteroid's rock and the suit, cannot
    // be moved by a hit, so the piece is always the lighter body, and a spin the piece has adds nothing to the speed.
    private Blow Strike(PieceContact touch)
    {
        var mass = touch.Other is RigidBody3D other ? other.Mass : double.PositiveInfinity;
        return new Blow(touch.Parts, Knocking.Energy(touch.Piece.Mass, mass, Approach(touch)));
    }

    // How fast the piece and what it touched came together along the normal, going by where each was heading before
    // the step, because the step has already slowed them. A touch of two pieces moving apart is no hit.
    private double Approach(PieceContact touch)
    {
        var before = _before.GetValueOrDefault(touch.Piece) - OtherBefore(touch);
        return Math.Max(0, before.Dot(touch.Normal));
    }

    private Vector3 OtherBefore(PieceContact touch) =>
        touch.Other is RigidBody3D piece && _before.TryGetValue(piece, out var noted) ? noted : touch.OtherVelocity;
}

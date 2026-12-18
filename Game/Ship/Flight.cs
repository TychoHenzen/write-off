using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The flight of a piece the air of a blowout threw. It passes through the fixed ship, so the cable along the wall or
/// the frame at the edge of the hole cannot jam it, until it is clear of the room that blew out. Then it bumps into
/// the ship again.
/// </summary>
public partial class Flight : Node
{
    // ASSUMPTION: a piece that is still near the room after 5 s is stuck on something, so it collides again regardless.
    private const int GiveUpFrames = 300;

    private ShipView _ship = null!;
    private RigidBody3D _body = null!;
    private CollisionObject3D _fixed = null!;
    private IReadOnlyList<Box> _room = [];
    private float _radius;
    private int _frames;

    /// <summary>
    /// Lets <paramref name="body"/>, thrown by the blowout <paramref name="cut"/>, fly through the ship.
    /// </summary>
    public static void Start(ShipView ship, RigidBody3D body, Severance cut)
    {
        var fixedShip = ship.Bodies.Of(ship.Graph.Keel);
        body.AddCollisionExceptionWith(fixedShip);
        var piece = ship.Bodies.Free.LooseOf(body, ship)?.Piece;
        CutEffects.Of(ship).AddChild(new Flight
        {
            _ship = ship,
            _body = body,
            _fixed = fixedShip,
            _room = cut.BlownSpaces,
            _radius = piece is null ? 0 : piece.Parts.Max(part => part.Shape.Bounds().Size.Length()) / 2,
        });
    }

    public override void _PhysicsProcess(double delta)
    {
        _frames++;
        if (IsInstanceValid(_body) && _frames < GiveUpFrames && !Clear())
        {
            return;
        }

        LiftException();
        QueueFree();
    }

    // The ship's fixed body may be gone by now, when the jaws let go of the ship and the piece stays in the bay.
    private void LiftException()
    {
        if (IsInstanceValid(_body) && IsInstanceValid(_fixed))
        {
            _body.RemoveCollisionExceptionWith(_fixed);
        }
    }

    // Clear of the room once no part of the piece can still lie in it.
    private bool Clear()
    {
        var at = PieceBodies.CenterIn(_ship, _body).ToNumerics();
        return _room.All(space => System.Numerics.Vector3.Distance(space.ClosestPoint(at), at) > _radius);
    }
}

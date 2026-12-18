using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// Reads which touches of the free pieces began in the physics engine's last step. A touch that goes on is no new hit,
/// so a piece that rests on a plate, or rides along it, hits nothing again.
/// </summary>
public sealed class PieceContacts
{
    private readonly ShipView _ship;
    private HashSet<Shapes> _touching = [];

    public PieceContacts(ShipView ship) => _ship = ship;

    /// <summary>
    /// The touches of <paramref name="pieces"/> with other collision objects that were not there the step before. The
    /// engine reports every point of a flat touch, and all of them are one touch.
    /// </summary>
    public IReadOnlyList<PieceContact> Begun(IEnumerable<RigidBody3D> pieces)
    {
        var now = pieces.SelectMany(Read).DistinctBy(each => each.Shapes).ToList();
        var fresh = now.Where(each => !_touching.Contains(each.Shapes));
        var begun = fresh.Select(each => each.Contact).OfType<PieceContact>().ToList();
        _touching = now.Select(each => each.Shapes).ToHashSet();
        return begun;
    }

    private IEnumerable<Reading> Read(RigidBody3D piece)
    {
        var state = PhysicsServer3D.BodyGetDirectState(piece.GetRid());
        return Enumerable.Range(0, state.GetContactCount())
            .Where(index => state.GetContactColliderObject(index) is CollisionObject3D)
            .Select(index => ReadAt(piece, state, index));
    }

    private Reading ReadAt(RigidBody3D piece, PhysicsDirectBodyState3D state, int index)
    {
        var other = (CollisionObject3D)state.GetContactColliderObject(index);
        var shapes = new Shapes(
            piece.GetInstanceId(),
            state.GetContactLocalShape(index),
            state.GetContactColliderId(index),
            state.GetContactColliderShape(index));

        // A cut in this frame moved shapes between bodies, so the engine's indices name no part. The touch still counts
        // as going on, so it does not begin again next tick.
        if (ShapeOrder.Shifted(piece) || ShapeOrder.Shifted(other))
        {
            return new Reading(shapes, null);
        }

        var parts = new[] { PartAt(piece, shapes.Local), PartAt(other, shapes.OtherShape) }.OfType<PartId>().ToList();

        // The engine points the normal at the piece, from what it touched.
        var normal = -state.GetContactLocalNormal(index);
        return new Reading(shapes, new PieceContact(piece, other, parts, normal, Velocity(state, index)));
    }

    private static Vector3 Velocity(PhysicsDirectBodyState3D state, int index) =>
        state.GetContactColliderVelocityAtPosition(index);

    // The shape's node is named after the part it shows, which is how a ray hit finds the part it struck. A shape of
    // anything else, such as the asteroid's rock, is named for no part of the ship.
    private PartId? PartAt(CollisionObject3D body, int shape)
    {
        if (body.ShapeOwnerGetOwner(body.ShapeFindOwner(shape)) is not CollisionShape3D node)
        {
            return null;
        }

        var part = new PartId(node.Name);
        return _ship.Graph.Has(part) ? part : null;
    }

    // Which shape of which piece touched which shape of what object.
    private readonly record struct Shapes(ulong Piece, int Local, ulong Other, int OtherShape);

    private readonly record struct Reading(Shapes Shapes, PieceContact? Contact);
}

using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Which body carries each part: the clamped ship, or the rigid body of a free piece. New piece bodies go under the
/// ship's node, so they keep the ship's frame as their local frame.
/// </summary>
public sealed class ShipBodies
{
    private readonly Dictionary<PartId, CollisionObject3D> _bodies = [];
    private readonly Node3D _ship;

    public ShipBodies(Node3D ship) => _ship = ship;

    /// <exception cref="KeyNotFoundException">No body carries this part.</exception>
    public CollisionObject3D Of(PartId part) => _bodies[part];

    public void Put(PartId part, CollisionObject3D body) => _bodies[part] = body;

    /// <summary>
    /// Each free piece, with its centre of mass in the local frame of <paramref name="frame"/>. The clamped ship is
    /// not free.
    /// </summary>
    public IReadOnlyList<LoosePiece> Loose(StructureGraph graph, Node3D frame) =>
        _bodies.Where(entry => entry.Value is RigidBody3D)
            .GroupBy(entry => (RigidBody3D)entry.Value, entry => entry.Key)
            .Select(group => new LoosePiece(graph.PieceOf(group.First()), CenterIn(frame, group.Key)))
            .ToList();

    /// <summary>
    /// Moves the leaving half of <paramref name="split"/> onto a new rigid body and returns it. Both halves keep the
    /// motion they had: each centre of mass moves on with the velocity its point had before.
    /// </summary>
    public RigidBody3D Divide(PieceSplit split, StructureGraph graph)
    {
        var old = _bodies[split.Staying[0]];
        var before = PieceBodies.StateOf(old);
        var piece = PieceBodies.Create(old);
        _ship.AddChild(piece);
        foreach (var part in split.Leaving)
        {
            PartNodes.Move(old, piece, part);
            _bodies[part] = piece;
        }

        PieceBodies.Settle(piece, graph.PieceOf(split.Leaving[0]), before);
        if (old is RigidBody3D staying)
        {
            PieceBodies.Settle(staying, graph.PieceOf(split.Staying[0]), before);
        }

        return piece;
    }

    /// <summary>
    /// After a cut that split nothing off: the free piece holding <paramref name="part"/> takes its new mass and
    /// centre, which the lance's slag can change. The clamped ship has neither.
    /// </summary>
    public void Resettle(PartId part, StructureGraph graph)
    {
        if (_bodies[part] is RigidBody3D rigid)
        {
            PieceBodies.Settle(rigid, graph.PieceOf(part), PieceBodies.StateOf(rigid));
        }
    }

    private static System.Numerics.Vector3 CenterIn(Node3D frame, RigidBody3D body) =>
        frame.ToLocal(body.GlobalTransform * body.CenterOfMass).ToNumerics();
}

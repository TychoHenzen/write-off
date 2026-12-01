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
    /// Takes away the body of <paramref name="part"/>, a free piece of one part that the strip bench took apart. The
    /// body leaves the scene tree at once, so no ray finds it again.
    /// </summary>
    public void Remove(PartId part)
    {
        var body = _bodies[part];
        _bodies.Remove(part);
        _ship.RemoveChild(body);
        body.QueueFree();
    }

    /// <summary>After a slice: the plate takes its new shape, and its offcut joins its body.</summary>
    public void Reshape(Sliced sliced, StructureGraph graph, PartLooks looks)
    {
        var body = _bodies[sliced.Part];
        var part = graph.Part(sliced.Part);
        var offcut = graph.Part(sliced.Offcut);
        PartNodes.Reshape(body, part, looks.For(part));
        PartNodes.Add(body, offcut, looks.For(offcut));
        _bodies[offcut.Id] = body;
    }

    /// <summary>The rigid body of each free piece. The clamped ship is not free.</summary>
    public IEnumerable<RigidBody3D> Pieces() => _bodies.Values.OfType<RigidBody3D>().Distinct();

    /// <summary>Each free piece, with its centre of mass in the local frame of <paramref name="frame"/>.</summary>
    public IReadOnlyList<LoosePiece> Loose(StructureGraph graph, Node3D frame) =>
        _bodies.Where(entry => entry.Value is RigidBody3D)
            .GroupBy(entry => (RigidBody3D)entry.Value, entry => entry.Key)
            .Select(group => new LoosePiece(
                graph.PieceOf(group.First()),
                PieceBodies.CenterIn(frame, group.Key).ToNumerics()))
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
}

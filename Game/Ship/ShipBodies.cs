using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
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

    /// <summary>The free pieces' bodies, the piece each carries, and which are awake.</summary>
    public FreePieces Free { get; } = new();

    /// <exception cref="KeyNotFoundException">No body carries this part.</exception>
    public CollisionObject3D Of(PartId part) => _bodies[part];

    /// <summary>The free piece <paramref name="grapple"/> holds, or null when there is none.</summary>
    public RigidBody3D? HeldBy(Grapple grapple) =>
        grapple.Tether is { } tether ? _bodies.GetValueOrDefault(tether.Part) as RigidBody3D : null;

    public void Put(PartId part, CollisionObject3D body) => _bodies[part] = body;

    /// <summary>
    /// Takes the bodies <paramref name="gone"/> out of the scene tree at once, so no ray finds them again, and forgets
    /// the parts and free pieces they carry.
    /// </summary>
    public void Discard(IReadOnlySet<CollisionObject3D> gone)
    {
        var parts = _bodies.Where(entry => gone.Contains(entry.Value)).Select(entry => entry.Key).ToList();
        parts.ForEach(part => _bodies.Remove(part));
        gone.OfType<RigidBody3D>().ToList().ForEach(Free.Forget);
        Nodes.Discard(gone);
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

        Settle(piece, graph.PieceOf(split.Leaving[0]), before);
        if (old is RigidBody3D staying)
        {
            Settle(staying, graph.PieceOf(split.Staying[0]), before);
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
            Settle(rigid, graph.PieceOf(part), PieceBodies.StateOf(rigid));
        }
    }

    /// <summary>Every change to a free piece ends here, so no body carries a piece older than that.</summary>
    public void Settle(RigidBody3D body, Piece piece, BodyState before)
    {
        PieceBodies.Settle(body, piece, before);
        Free.Carry(body, piece);
    }
}

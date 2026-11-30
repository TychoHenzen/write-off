using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// Shows a structure graph in the bay. The node sits at the ship's origin, so part positions need no offset. Every
/// body under it keeps the ship's frame as its own local frame, so a part's nodes never move within their body.
/// </summary>
public partial class ShipView : Node3D
{
    private readonly Dictionary<PartId, CollisionObject3D> _bodies = [];

    [Export]
    public Material FrameMaterial { get; set; } = null!;

    [Export]
    public Material PlateMaterial { get; set; } = null!;

    [Export]
    public Material ComponentMaterial { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown, as it stands after the last cut. Set by <see cref="Build"/>.</summary>
    public StructureGraph Graph { get; private set; } = null!;

    /// <summary>
    /// Builds the ship's nodes. Assembly has checked that every part reaches the keel, so the whole ship starts as one
    /// static body, held by the jaws.
    /// </summary>
    public void Build(StructureGraph graph)
    {
        Graph = graph;
        var clamped = new StaticBody3D { Name = "Clamped" };
        foreach (var part in graph.Parts)
        {
            PartNodes.Add(clamped, part, MaterialFor(part.Kind));
            _bodies[part.Id] = clamped;
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    /// <summary>The body that carries a part: the clamped ship, or the rigid body of a free piece.</summary>
    public CollisionObject3D BodyOf(PartId part) => _bodies[part];

    /// <summary>
    /// Shows a cut: the joint's marker goes, and a piece that split off gets a rigid body of its own.
    /// </summary>
    public void Apply(Severance severance)
    {
        Graph = severance.Graph;
        Overlay.Unmark(severance.Severed.Id);
        if (severance.Split is { } split)
        {
            Divide(split);
        }
    }

    // Both halves keep the motion they had: each centre of mass moves on with the velocity its point had before.
    private void Divide(PieceSplit split)
    {
        var old = _bodies[split.Staying[0]];
        var before = PieceBodies.StateOf(old);
        var piece = PieceBodies.Create(old);
        AddChild(piece);
        foreach (var part in split.Leaving)
        {
            PartNodes.Move(old, piece, part);
            _bodies[part] = piece;
        }

        Overlay.Carry(split.Leaving.SelectMany(Graph.JointsOf).Select(joint => joint.Id).Distinct(), piece);
        PieceBodies.Settle(piece, Graph.PieceOf(split.Leaving[0]), before);
        if (old is RigidBody3D staying)
        {
            PieceBodies.Settle(staying, Graph.PieceOf(split.Staying[0]), before);
        }
    }

    private Material MaterialFor(PartKind kind) => kind switch
    {
        PartKind.Frame => FrameMaterial,
        PartKind.Plate => PlateMaterial,
        PartKind.Component => ComponentMaterial,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown part kind."),
    };
}

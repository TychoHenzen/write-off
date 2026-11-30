using System;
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
    public ShipView() => Bodies = new ShipBodies(this);

    [Export]
    public Material FrameMaterial { get; set; } = null!;

    [Export]
    public Material PlateMaterial { get; set; } = null!;

    [Export]
    public Material ComponentMaterial { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown, as it stands after the last change. Set by <see cref="Build"/>.</summary>
    public StructureGraph Graph { get; private set; } = null!;

    /// <summary>Which body carries each part.</summary>
    public ShipBodies Bodies { get; }

    /// <summary>Builds the ship's nodes. Every part reaches the keel, so the ship starts as one static body.</summary>
    public void Build(StructureGraph graph)
    {
        Graph = graph;
        var clamped = new StaticBody3D { Name = "Clamped" };
        foreach (var part in graph.Parts)
        {
            PartNodes.Add(clamped, part, MaterialFor(part.Kind));
            Bodies.Put(part.Id, clamped);
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    /// <summary>The body that carries a part: the clamped ship, or the rigid body of a free piece.</summary>
    public CollisionObject3D BodyOf(PartId part) => Bodies.Of(part);

    /// <summary>
    /// Shows a change: a severed joint loses its marker, a sliced plate takes its new shape with its offcut on the same
    /// body, and a drained part gets lighter. A piece that split off gets a rigid body of its own.
    /// </summary>
    public void Apply(ShipChange change)
    {
        Graph = change.Graph;
        var touched = Show(change);
        if (change.Split is not PieceSplit split)
        {
            Bodies.Resettle(touched, Graph);
            return;
        }

        var piece = Bodies.Divide(split, Graph);
        Overlay.Carry(split.Leaving.SelectMany(Graph.JointsOf).Select(joint => joint.Id).Distinct(), piece);
    }

    // Shows what the change did, and returns a part of the piece it was made on.
    private PartId Show(ShipChange change) => change switch
    {
        Severance severance => Unmark(severance.Severed),
        Sliced sliced => Reshape(sliced),
        Drained drained => drained.Part,
        _ => throw new ArgumentOutOfRangeException(nameof(change), change, "Unknown kind of change."),
    };

    private PartId Unmark(Joint severed)
    {
        Overlay.Unmark(severed.Id);
        return severed.A;
    }

    private PartId Reshape(Sliced sliced)
    {
        var body = Bodies.Of(sliced.Part);
        var part = Graph.Part(sliced.Part);
        var offcut = Graph.Part(sliced.Offcut);
        PartNodes.Reshape(body, part, MaterialFor(part.Kind));
        PartNodes.Add(body, offcut, MaterialFor(offcut.Kind));
        Bodies.Put(offcut.Id, body);
        return part.Id;
    }

    private Material MaterialFor(PartKind kind) =>
        new PartPalette(FrameMaterial, PlateMaterial, ComponentMaterial).For(kind);
}

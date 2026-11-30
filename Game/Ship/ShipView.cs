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
    private readonly ShipBodies _bodies;

    public ShipView() => _bodies = new ShipBodies(this);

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
            _bodies.Put(part.Id, clamped);
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    /// <summary>The body that carries a part: the clamped ship, or the rigid body of a free piece.</summary>
    public CollisionObject3D BodyOf(PartId part) => _bodies.Of(part);

    /// <summary>
    /// Shows a cut. A severed joint's marker goes; a sliced plate takes its new shape, with its offcut beside it on
    /// the same body. A piece that split off gets a rigid body of its own.
    /// </summary>
    public void Apply(Cut cut)
    {
        Graph = cut.Graph;
        var touched = Show(cut);
        if (cut.Split is PieceSplit split)
        {
            var piece = _bodies.Divide(split, Graph);
            Overlay.Carry(split.Leaving.SelectMany(Graph.JointsOf).Select(joint => joint.Id).Distinct(), piece);
        }
        else
        {
            _bodies.Resettle(touched, Graph);
        }
    }

    // Shows what the cut changed, and returns a part of the piece it was made on.
    private PartId Show(Cut cut) => cut switch
    {
        Severance severance => Unmark(severance.Severed),
        Sliced sliced => Reshape(sliced),
        _ => throw new ArgumentOutOfRangeException(nameof(cut), cut, "Unknown kind of cut."),
    };

    private PartId Unmark(Joint severed)
    {
        Overlay.Unmark(severed.Id);
        return severed.A;
    }

    private PartId Reshape(Sliced sliced)
    {
        var body = _bodies.Of(sliced.Part);
        var part = Graph.Part(sliced.Part);
        var offcut = Graph.Part(sliced.Offcut);
        PartNodes.Reshape(body, part, MaterialFor(part.Kind));
        PartNodes.Add(body, offcut, MaterialFor(offcut.Kind));
        _bodies.Put(offcut.Id, body);
        return part.Id;
    }

    private Material MaterialFor(PartKind kind) =>
        new PartPalette(FrameMaterial, PlateMaterial, ComponentMaterial).For(kind);
}

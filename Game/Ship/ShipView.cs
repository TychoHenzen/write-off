using System;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// Shows a structure graph in the bay. The node sits at the ship's origin, so part positions need no offset.
/// </summary>
public partial class ShipView : Node3D
{
    [Export]
    public Material FrameMaterial { get; set; } = null!;

    [Export]
    public Material PlateMaterial { get; set; } = null!;

    [Export]
    public Material ComponentMaterial { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown. Set by <see cref="Build"/>.</summary>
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
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    private Material MaterialFor(PartKind kind) => kind switch
    {
        PartKind.Frame => FrameMaterial,
        PartKind.Plate => PlateMaterial,
        PartKind.Component => ComponentMaterial,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown part kind."),
    };
}

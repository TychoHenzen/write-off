using System;
using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Shows a structure graph in the bay. The node sits at the ship's origin, so part positions need no offset. Every
/// body under it keeps the ship's frame as its own local frame, so a part's nodes never move within their body.
/// </summary>
public partial class ShipView : Node3D
{
    private PartLooks _looks = null!;

    public ShipView() => Bodies = new ShipBodies(this);

    [Export]
    public ShipArt Art { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown, as it stands after the last change. Set by <see cref="Build"/>.</summary>
    public StructureGraph Graph { get; private set; } = null!;

    /// <summary>Which body carries each part.</summary>
    public ShipBodies Bodies { get; private set; }

    /// <summary>
    /// Builds the ship's nodes in place of those of any ship shown before. Every part reaches the keel, so the ship
    /// starts as one static body.
    /// </summary>
    public void Build(StructureGraph graph, MaterialOverlay overlay)
    {
        Nodes.Discard(GetChildren().OfType<CollisionObject3D>());
        Overlay.Forget();
        Bodies = new ShipBodies(this);
        Graph = graph;
        _looks = new PartLooks(new PartPalette(Art), overlay);
        var clamped = new StaticBody3D { Name = "Clamped" };
        foreach (var part in graph.Parts)
        {
            PartNodes.Add(clamped, part, _looks.For(part));
            Bodies.Put(part.Id, clamped);
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    /// <summary>
    /// Shows a change: a severed joint loses its marker, a sliced plate takes its new shape with its offcut on the same
    /// body, a drained part gets lighter, and a stripped part becomes its components. A split-off piece gets a body.
    /// </summary>
    public void Apply(ShipChange change)
    {
        Graph = change.Graph;
        if (change is Stripped stripped)
        {
            ComponentBodies.Replace(Bodies, stripped, _looks);
            return;
        }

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
        Severance severance => Unmark(severance),
        Sliced sliced => Reshape(sliced),
        Drained drained => drained.Part,
        _ => throw new ArgumentOutOfRangeException(nameof(change), change, "Unknown kind of change."),
    };

    private PartId Unmark(Severance cut)
    {
        Overlay.Unmark(cut.Severed.Id);
        CutFire.Light(this, cut);
        return cut.Severed.A;
    }

    private PartId Reshape(Sliced sliced)
    {
        Bodies.Reshape(sliced, Graph, _looks);
        return sliced.Part;
    }
}

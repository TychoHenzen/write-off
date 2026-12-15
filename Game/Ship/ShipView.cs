using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using ShipHazards = WriteOff.Core.Ships.HazardTunables;

namespace WriteOff.Game.Ship;

/// <summary>
/// Shows a structure graph in the bay. The node sits at the ship's origin, so part positions need no offset. Every
/// body under it keeps the ship's frame as its own local frame, so a part's nodes never move within their body.
/// </summary>
public partial class ShipView : Node3D
{
    public ShipView() => Bodies = new ShipBodies(this);

    [Export]
    public ShipArt Art { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown, as it stands after the last change. Set by <see cref="Build"/>.</summary>
    public StructureGraph Graph { get; private set; } = null!;

    /// <summary>Which body carries each part.</summary>
    public ShipBodies Bodies { get; private set; }

    /// <summary>What a live cut sets off: how fast a blowout throws things, and how long fire and air show.</summary>
    public ShipHazards Hazards { get; } = DataFiles.Load<ShipHazards>("hazards.json");

    /// <summary>How the ship's parts are drawn, as of the last <see cref="Build"/>.</summary>
    public PartLooks Looks { get; private set; } = null!;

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
        Looks = new PartLooks(new PartPalette(Art), overlay);
        var clamped = new StaticBody3D { Name = "Clamped" };
        foreach (var part in graph.Parts)
        {
            PartNodes.Add(clamped, part, Looks.For(part));
            Bodies.Put(part.Id, clamped);
        }

        Overlay.Mark(clamped, graph.Joints);
        AddChild(clamped);
    }

    /// <summary>
    /// Shows a change: a severed joint loses its marker, a sliced plate takes its new shape with its offcut on the same
    /// body, a drained part gets lighter, and a stripped part becomes its components. A split-off piece gets a body. A
    /// cut that blew a room out then throws what the air catches out through the hole.
    /// </summary>
    public void Apply(ShipChange change)
    {
        Show(change);
        if (change is Severance { BlewOut: true } cut)
        {
            RoomBlowout.Open(this, cut);
        }
    }

    private void Show(ShipChange change)
    {
        Graph = change.Graph;
        if (change is Stripped stripped)
        {
            ComponentBodies.Replace(Bodies, stripped, Looks);
            return;
        }

        var touched = ShipChanges.Show(this, change);
        if (change.Split is not PieceSplit split)
        {
            Bodies.Resettle(touched, Graph);
            return;
        }

        var piece = Bodies.Divide(split, Graph);
        Overlay.Carry(split.Leaving.SelectMany(Graph.JointsOf).Select(joint => joint.Id).Distinct(), piece);
    }
}

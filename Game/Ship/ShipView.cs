using System.Collections.Generic;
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

    // The pieces wear where they hit, for as long as the view stands.
    public override void _Ready() => AddChild(new PieceKnocks { Ship = this });

    [Export]
    public ShipArt Art { get; set; } = null!;

    [Export]
    public StructureOverlay Overlay { get; set; } = null!;

    /// <summary>The ship being shown, as it stands after the last change. Set by <see cref="Build"/>.</summary>
    public StructureGraph Graph { get; private set; } = null!;

    /// <summary>Whether a ship is shown: false from <see cref="Clear"/> until the next <see cref="Build"/>.</summary>
    public bool Shown { get; private set; }

    /// <summary>Which body carries each part.</summary>
    public ShipBodies Bodies { get; }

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
        Clear([]);
        Graph = graph;
        Shown = true;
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
    /// Takes the ship and every free piece of it out of the bay, but the free pieces <paramref name="kept"/>, which
    /// stay where they lie. The fire and the air that cuts set off on the ship go with it. <see cref="Graph"/> stays
    /// what it was, for a ship that is shown no more has no graph to read, and the pieces kept still carry its parts.
    /// </summary>
    public void Clear(IReadOnlyCollection<RigidBody3D> kept)
    {
        Bodies.Discard(GetChildren().OfType<CollisionObject3D>().Except(kept).ToHashSet());
        Overlay.Forget(kept);
        CutEffects.Remove(this);
        Shown = false;
    }

    /// <summary>Takes the free pieces <paramref name="gone"/> out of the bay, and the markers they carried.</summary>
    public void Discard(IReadOnlyCollection<RigidBody3D> gone)
    {
        Overlay.ForgetOn(gone);
        Bodies.Discard(gone.ToHashSet<CollisionObject3D>());
    }

    /// <summary>
    /// Shows a change: a severed joint loses its marker, a sliced plate takes its new shape with its offcut on the same
    /// body, a drained part gets lighter, a stripped part becomes its components, and a knocked part shows its new
    /// condition. A split-off piece gets a body. A cut that blew a room out then throws what the air catches out
    /// through the hole.
    /// </summary>
    public void Apply(ShipChange change)
    {
        Graph = change.Graph;
        ShipChanges.Show(this, change);
        if (change is Severance { BlewOut: true } cut)
        {
            RoomBlowout.Open(this, cut);
        }
    }
}

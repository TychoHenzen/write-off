using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the fire in the docked hauler's past: every panel of its reactor room is drawn scorched, every
/// cable there is drawn as a melted cable that sags below its box and still collides as its box, no other panel is
/// drawn burnt, and the log terminal in the reactor room shows the damage-control log entry and the crew message about
/// the fire.
/// </summary>
public partial class BurntReactorSmoke : Node
{
    private const string Room = "reactor4";

    // A box is drawn as 12 triangles, and collides as its 8 corners.
    private const int BoxFaceCorners = 36;
    private const int BoxCorners = 8;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var parts = Bay.Ship.Graph.Parts;
        var plates = parts.Where(part => part.Kind == PartKind.Plate).ToList();
        var panels = plates.Where(InRoom).ToList();
        var cables = parts.Where(part => part.Look.StartsWith("cable-", StringComparison.Ordinal)
            && part.Id.Value.EndsWith($"-{Room}", StringComparison.Ordinal)).ToList();
        SmokeChecks.ExpectAbove(panels.Count, 0, "the panels of the reactor room");
        SmokeChecks.ExpectAbove(cables.Count, 0, "the cables of the reactor room");
        SmokeChecks.ExpectEqual(Drawn(panels, "Scorched"), panels.Count, "the reactor room's panels drawn scorched");
        ExpectMelted(cables);
        var unburnt = plates.Except(panels).Count(part => Overlay(part.Id) is null);
        SmokeChecks.ExpectEqual(unburnt, plates.Count - panels.Count, "the other rooms' panels drawn unburnt");
        ExpectScreen(parts.Where(InRoom).Single(part => part.Look == "log-terminal").Id);
        SmokeChecks.Pass(this);
    }

    private static bool InRoom(Part part) => part.Id.Value.StartsWith($"{Room}-", StringComparison.Ordinal);

    // A melted cable is drawn as a sheath of far more corners than a box over a bare copper core, with no overlay.
    private void ExpectMelted(List<Part> cables)
    {
        var art = Bay.Ship.Art.MeltedCable ?? throw new InvalidOperationException("The bay draws no melted cable.");
        var melted = cables.Count(cable => IsMelted(Mesh(cable.Id), art));
        SmokeChecks.ExpectEqual(melted, cables.Count, "the reactor room's cables drawn as melted cables");
        var boxes = cables.Count(cable => Collider(cable.Id) is ConvexPolygonShape3D { Points.Length: BoxCorners });
        SmokeChecks.ExpectEqual(boxes, cables.Count, "the reactor room's cables colliding as their boxes");
        var longest = cables.MaxBy(cable => MathF.Max(cable.Shape.Bounds().Size.X, cable.Shape.Bounds().Size.Z))!;
        var box = longest.Shape.Bounds();
        var hangs = box.Center.Y - (box.Size.Y / 2) - Mesh(longest.Id).Mesh.GetAabb().Position.Y;
        SmokeChecks.ExpectAbove(hangs, box.Size.Y, "how far below its box the room's longest cable hangs, in metres");
    }

    private static bool IsMelted(MeshInstance3D mesh, MeltedCableArt art)
    {
        var drawn = Enumerable.Range(0, mesh.Mesh.GetSurfaceCount()).Select(mesh.Mesh.SurfaceGetMaterial);
        return mesh.MaterialOverlay is null && drawn.SequenceEqual([art.Sheath, art.Core])
            && mesh.Mesh.GetFaces().Length > BoxFaceCorners;
    }

    private MeshInstance3D Mesh(PartId part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part), part);

    private Shape3D Collider(PartId part) => Bay.Ship.Bodies.Of(part).GetNode<CollisionShape3D>(part.Value).Shape;

    private int Drawn(IEnumerable<Part> parts, string mark) =>
        parts.Count(part => Overlay(part.Id) == Bay.Ship.Art.Marks[mark]);

    private Material? Overlay(PartId part) => Mesh(part).MaterialOverlay;

    private void ExpectScreen(PartId terminal)
    {
        var tunables = DataFiles.Load<GeneratorTunables>("generator.json");
        var documents = ShipGenerator.Generate(tunables.Seed, tunables).Documents;
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(terminal), terminal);
        var screen = mesh.GetChildren().OfType<Label3D>().Single().Text;
        var kinds = documents.Where(document => screen.Contains(document.Text, StringComparison.Ordinal))
            .Select(document => document.Kind);
        SmokeChecks.ExpectEqual(
            string.Join(", ", kinds),
            $"{DocumentKind.DamageControlLog}, {DocumentKind.CrewMessage}",
            "the documents the reactor room's log terminal shows");
    }
}

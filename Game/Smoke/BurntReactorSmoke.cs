using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the fire in the past of the first hauler from the generator file's seed up that had one, docked
/// in the bay: every panel of its reactor room is drawn scorched, every cable there is drawn as a melted cable whose
/// copper core runs inside the box it collides as, no other panel is drawn burnt, and the log terminal in the reactor
/// room shows the damage-control log entry and the crew message about the fire.
/// </summary>
public partial class BurntReactorSmoke : Node
{
    private const string Room = "reactor4";
    private const int SeedsSearched = 20;
    private const int SettleFrames = 5;

    // A box is drawn as 12 triangles, and collides as its 8 corners. A melted cable's core is its second surface.
    private const int BoxFaceCorners = 36;
    private const int BoxCorners = 8;
    private const int CoreSurface = 1;

    // In metres: how far a core's corner may stray out of its box by rounding alone.
    private const float Rounding = 0.001f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var seed = Enumerable.Range(tunables.Seed, SeedsSearched).First(candidate => Burnt(candidate, tunables));
        new Berth(Bay, DataFiles.Load<BayLayout>("bay.json"), new Shipyard(tunables, Bay.Ship.Art)).DockSeed(seed);
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);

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
        var terminal = parts.Where(InRoom).Single(part => part.Look == "log-terminal").Id;
        ExpectScreen(terminal, ShipGenerator.Generate(seed, tunables).Documents);
        SmokeChecks.Pass(this);
    }

    private static bool Burnt(int seed, GeneratorTunables tunables) =>
        ShipGenerator.Generate(seed, tunables).History
            .Any(served => served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor });

    private static bool InRoom(Part part) => part.Id.Value.StartsWith($"{Room}-", StringComparison.Ordinal);

    // A melted cable is drawn as a sheath of far more corners than a box over a bare copper core, with no overlay.
    private void ExpectMelted(List<Part> cables)
    {
        var art = Bay.Ship.Art.MeltedCable ?? throw new InvalidOperationException("The bay draws no melted cable.");
        var melted = cables.Count(cable => IsMelted(Mesh(cable.Id), art));
        SmokeChecks.ExpectEqual(melted, cables.Count, "the reactor room's cables drawn as melted cables");
        var boxes = cables.Count(cable => Collider(cable.Id) is ConvexPolygonShape3D { Points.Length: BoxCorners });
        SmokeChecks.ExpectEqual(boxes, cables.Count, "the reactor room's cables colliding as their boxes");
        var cored = cables.Count(CoreInBox);
        SmokeChecks.ExpectEqual(cored, cables.Count, "the reactor room's cables whose copper core runs in their box");
    }

    private static bool IsMelted(MeshInstance3D mesh, MeltedCableArt art)
    {
        var drawn = Enumerable.Range(0, mesh.Mesh.GetSurfaceCount()).Select(mesh.Mesh.SurfaceGetMaterial);
        return mesh.MaterialOverlay is null && drawn.SequenceEqual([art.Sheath, art.Core])
            && mesh.Mesh.GetFaces().Length > BoxFaceCorners;
    }

    // The mesh and the part's box are both in the ship's frame.
    private bool CoreInBox(Part cable)
    {
        var bounds = cable.Shape.Bounds();
        var size = bounds.Size.ToGodot();
        var box = new Aabb(bounds.Center.ToGodot() - (size / 2), size).Grow(Rounding);
        var core = ((ArrayMesh)Mesh(cable.Id).Mesh).SurfaceGetArrays(CoreSurface)[(int)Godot.Mesh.ArrayType.Vertex];
        return core.AsVector3Array().All(box.HasPoint);
    }

    private MeshInstance3D Mesh(PartId part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part), part);

    private Shape3D Collider(PartId part) => Bay.Ship.Bodies.Of(part).GetNode<CollisionShape3D>(part.Value).Shape;

    private int Drawn(IEnumerable<Part> parts, string mark) =>
        parts.Count(part => Overlay(part.Id) == Bay.Ship.Art.Marks[mark]);

    private Material? Overlay(PartId part) => Mesh(part).MaterialOverlay;

    private void ExpectScreen(PartId terminal, IReadOnlyList<Document> documents)
    {
        var screen = Mesh(terminal).GetChildren().OfType<Label3D>().Single().Text;
        var kinds = documents.Where(document => screen.Contains(document.Text, StringComparison.Ordinal))
            .Select(document => document.Kind);
        SmokeChecks.ExpectEqual(
            string.Join(", ", kinds),
            $"{DocumentKind.DamageControlLog}, {DocumentKind.CrewMessage}",
            "the documents the reactor room's log terminal shows");
    }
}

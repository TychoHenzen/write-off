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
/// A scripted check of the fire in the docked hauler's past: every panel of its reactor room is drawn scorched and
/// every cable there with melted insulation, no other panel is drawn burnt, and the log terminal in the reactor room
/// shows the damage-control log entry and the crew message about the fire.
/// </summary>
public partial class BurntReactorSmoke : Node
{
    private const string Room = "reactor4";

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
        var melted = Drawn(cables, "MeltedInsulation");
        SmokeChecks.ExpectEqual(melted, cables.Count, "the reactor room's cables drawn with melted insulation");
        var unburnt = plates.Except(panels).Count(part => Overlay(part.Id) is null);
        SmokeChecks.ExpectEqual(unburnt, plates.Count - panels.Count, "the other rooms' panels drawn unburnt");
        ExpectScreen(parts.Where(InRoom).Single(part => part.Look == "log-terminal").Id);
        SmokeChecks.Pass(this);
    }

    private static bool InRoom(Part part) => part.Id.Value.StartsWith($"{Room}-", StringComparison.Ordinal);

    private int Drawn(IEnumerable<Part> parts, string mark) =>
        parts.Count(part => Overlay(part.Id) == Bay.Ship.Art.Marks[mark]);

    private Material? Overlay(PartId part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part), part).MaterialOverlay;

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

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
/// copper core runs inside the box it collides as, each of its panels that faces space still shows its scorch under the
/// ring's pitting and ice, no other panel is drawn burnt, and the log terminal in the reactor room shows the
/// damage-control log entry and the crew message about the fire.
/// </summary>
public partial class BurntReactorSmoke : Node
{
    private const string Room = "reactor4";
    private const int SeedsSearched = 20;
    private const int SettleFrames = 5;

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
        MeltedCables.Expect(Bay.Ship, cables);
        var worn = panels.Where(part => part.Marks.Contains(PartMark.IceCrust)).ToList();
        SmokeChecks.ExpectAbove(worn.Count, 0, "the reactor room's panels that face space");
        SmokeChecks.ExpectEqual(
            Drawn(worn, "Scorched", "Pitted", "IceCrust"),
            worn.Count,
            "the reactor room's outer panels drawn scorched and worn");
        var unburnt = plates.Except(panels).Count(part => !IsDrawn(part, "Scorched"));
        SmokeChecks.ExpectEqual(unburnt, plates.Count - panels.Count, "the other rooms' panels drawn unburnt");
        var terminal = parts.Where(InRoom).Single(part => part.Look == "log-terminal").Id;
        ExpectScreen(terminal, ShipGenerator.Generate(seed, tunables).Documents);
        SmokeChecks.Pass(this);
    }

    private static bool Burnt(int seed, GeneratorTunables tunables) =>
        ShipGenerator.Generate(seed, tunables).History
            .Any(served => served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor });

    private static bool InRoom(Part part) => part.Id.Value.StartsWith($"{Room}-", StringComparison.Ordinal);

    private MeshInstance3D Mesh(PartId part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part), part);

    private int Drawn(IEnumerable<Part> parts, params string[] marks) =>
        parts.Count(part => marks.All(mark => IsDrawn(part, mark)));

    private bool IsDrawn(Part part, string mark) => MarkPasses.Drawn(Mesh(part.Id).MaterialOverlay).Contains(mark);

    private void ExpectScreen(PartId terminal, IReadOnlyList<Document> documents)
    {
        var screen = Mesh(terminal).GetChildren().OfType<Label3D>().Single().Text;
        var kinds = documents.Where(document => screen.Contains(document.Text, StringComparison.Ordinal))
            .Select(document => document.Kind);
        SmokeChecks.ExpectEqual(
            string.Join(", ", kinds),
            $"{DocumentKind.DamageControlLog}, {DocumentKind.CrewMessage}, {DocumentKind.MaintenanceRecord}, "
                + $"{DocumentKind.NavHistory}, {DocumentKind.CrewRoster}",
            "the documents the reactor room's log terminal shows");
    }
}

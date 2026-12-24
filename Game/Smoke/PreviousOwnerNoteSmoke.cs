using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay as the game starts it: the hauler of the generator file's seed is the early-era
/// Halvorsen Yards hauler the first note of the station's previous owner asks for, and the screen of the log terminal
/// in its reactor room stays dark until the player plugs in a power cell with the records key, and then shows that
/// note under its own heading, word for word, among the ship's other records.
/// </summary>
public partial class PreviousOwnerNoteSmoke : Node
{
    private const string ReactorRoom = "reactor4-";
    private const string LogTerminal = "log-terminal";
    private const string Heading = "NOTE";

    private const string FirstNote =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var hauler = ShipGenerator.Generate(tunables.Seed, tunables);
        SmokeChecks.ExpectEqual(tunables.Seed, 1, "the seed the bay starts from");
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, "Seed 1: Halvorsen Yards, early, 55 m", "the HUD's title");
        var held = hauler.Documents.Any(document => document.Text == FirstNote);
        SmokeChecks.ExpectEqual(held, true, "whether the seed's ship holds the first note");

        var terminal = Bay.Ship.Graph.Parts.Single(part =>
            part.Look == LogTerminal && part.Id.Value.StartsWith(ReactorRoom, StringComparison.Ordinal));
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(terminal.Id), terminal.Id);
        var screen = mesh.GetChildren().OfType<Label3D>().Single();
        SmokeChecks.ExpectEqual(
            screen.Text.EndsWith($"{Heading}\n{FirstNote}", StringComparison.Ordinal),
            true,
            "whether the words on the reactor room's log terminal end with the note");
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), false, "whether the dead log terminal's screen shows");
        ExpectDeadLook(mesh);
        await RecordsKeyCheck.ExpectPlugged(Bay, terminal.Id, screen);
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), true, "whether the powered log terminal's screen shows");
        SmokeChecks.ExpectEqual(DeadScreens.Shows(mesh), false, "whether the powered log terminal looks dead");
        SmokeChecks.Pass(this);
    }

    // A terminal drawn as a glowing model wears the dead look, with its glow off, until it is powered, and no other
    // part does. Where the assets repository is missing a terminal is a plain box with no glow, so it wears none.
    private void ExpectDeadLook(MeshInstance3D mesh)
    {
        var glows = mesh.Mesh.SurfaceGetMaterial(0) is StandardMaterial3D { EmissionEnabled: true };
        SmokeChecks.ExpectEqual(DeadScreens.Shows(mesh), glows, "whether the dead log terminal wears its dead look");
        if (glows)
        {
            var dead = (StandardMaterial3D)mesh.MaterialOverride;
            SmokeChecks.ExpectEqual(dead.EmissionEnabled, false, "whether the dead look still glows");
        }

        foreach (var part in Bay.Ship.Graph.Parts)
        {
            var shown = DeadScreens.Shows(PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id));
            var dead = glows && Computers.IsTerminal(part);
            SmokeChecks.ExpectEqual(shown, dead, $"whether {part.Id} wears the dead look");
        }
    }
}

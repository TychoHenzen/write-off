using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay as the game starts it: the hauler of the generator file's seed is the early-era
/// Halvorsen Yards hauler the first note of the station's previous owner asks for, and the screen of the log terminal
/// in its reactor room shows that note under its own heading, word for word.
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

    public override void _Ready()
    {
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
        SmokeChecks.ExpectEqual(screen.Text, $"{Heading}\n{FirstNote}", "the words on the reactor room's log terminal");
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), true, "whether the log terminal's screen shows");
        SmokeChecks.Pass(this);
    }
}

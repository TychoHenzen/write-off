using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay with the wreck that holds the first note of the station's previous owner in the jaws:
/// it is the early-era Halvorsen Yards hauler that note asks for, and the screen of the log terminal in its reactor
/// room shows the note under its own heading, word for word.
/// </summary>
public partial class PreviousOwnerNoteSmoke : Node
{
    private const string ReactorRoom = "reactor4-";
    private const string LogTerminal = "log-terminal";
    private const string FirstNote =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var world = StoryShelf.WorldOf(tunables);
        var holder = world.Hosts.Single(host => host.Held.Any(held => held.Id == "note-1"));
        SmokeChecks.ExpectEqual(holder.Ship.Stats.Maker, ShipMaker.HalvorsenYards, "the maker of the wreck holding it");
        SmokeChecks.ExpectEqual(holder.Ship.Stats.Era, ShipEra.Early, "the era of the wreck holding it");

        Bay.Berth.DockSeed(holder.Spot.Seed);
        await SmokeChecks.PhysicsFrames(GetTree(), 5);

        var ship = Bay.Ship.Graph;
        var terminal = ship.Parts.Single(part =>
            part.Look == LogTerminal && part.Id.Value.StartsWith(ReactorRoom, StringComparison.Ordinal));
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(terminal.Id), terminal.Id);
        var screen = mesh.GetChildren().OfType<Label3D>().Single();
        var shown = screen.Text.Contains($"NOTE\n{FirstNote}");
        SmokeChecks.ExpectEqual(shown, true, "the words on the reactor room's log terminal");
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), true, "whether the log terminal's screen shows");
        SmokeChecks.Pass(this);
    }
}

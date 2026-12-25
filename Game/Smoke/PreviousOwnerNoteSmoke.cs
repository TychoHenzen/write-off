using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the screen of the log terminal in a reactor room. On the wreck that holds the first note of the
/// station's previous owner, the early-era Halvorsen Yards hauler that note asks for, the screen is dark and holds the
/// note under its own heading, word for word, among the ship's other records. On the hauler the bay starts with the
/// screen stays dark until the player plugs in a power cell with the records key, and then shows.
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
        SmokeGui.SizeWindow(GetTree());
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        await ExpectNoteOnTheHolder(tunables);
        await ExpectPlugIn(tunables.Seed);
        SmokeChecks.Pass(this);
    }

    private async Task ExpectNoteOnTheHolder(GeneratorTunables tunables)
    {
        var world = StoryShelf.WorldOf(tunables);
        var holder = world.Hosts.Single(host => host.Held.Any(held => held.Id == "note-1"));
        SmokeChecks.ExpectEqual(holder.Ship.Stats.Maker, ShipMaker.HalvorsenYards, "the maker of the wreck holding it");
        SmokeChecks.ExpectEqual(holder.Ship.Stats.Era, ShipEra.Early, "the era of the wreck holding it");

        var (_, mesh, screen) = await ReactorScreenOf(holder.Spot.Seed);
        var shown = screen.Text.Contains($"NOTE\n{FirstNote}");
        SmokeChecks.ExpectEqual(shown, true, "the words on the reactor room's log terminal");
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), false, "whether the dead log terminal's screen shows");
        ExpectDeadLook(mesh);
    }

    // ASSUMPTION: the plug-in runs on the hauler the bay starts with, because on the wreck that holds the note
    // PartCutter.CutFree finds no battery bank it may cut free, and the key itself does not depend on the wreck.
    private async Task ExpectPlugIn(int startSeed)
    {
        var (terminal, mesh, screen) = await ReactorScreenOf(startSeed);
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), false, "whether the start hauler's dead screen shows");
        ExpectDeadLook(mesh);
        await RecordsKeyCheck.ExpectPlugged(Bay, terminal.Id, screen);
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), true, "whether the powered log terminal's screen shows");
        SmokeChecks.ExpectEqual(DeadScreens.Shows(mesh), false, "whether the powered log terminal looks dead");
    }

    private async Task<(Part Terminal, MeshInstance3D Mesh, Label3D Screen)> ReactorScreenOf(int seed)
    {
        Bay.Berth.DockSeed(seed);
        await SmokeChecks.PhysicsFrames(GetTree(), 5);
        var terminal = Bay.Ship.Graph.Parts.Single(part =>
            part.Look == LogTerminal && part.Id.Value.StartsWith(ReactorRoom, StringComparison.Ordinal));
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(terminal.Id), terminal.Id);
        return (terminal, mesh, mesh.GetChildren().OfType<Label3D>().Single());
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

using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the story as a player meets it. The ring map opens with the station and the wrecks and no
/// place. Aiming at the log terminal of the wreck that holds the crew message about the pods reads it, the notice says
/// it names a place, and the map then marks that place, where an anchor wreck waits with the next fragment.
/// </summary>
public partial class RingMapSmoke : Node
{
    private const string Fragment = "pods-away";
    private const string LogTerminal = "log-terminal";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(Bay.Story.Map.Visible, true, "whether the ring map opens on its key");
        var kinds = Bay.Story.Map.Marks.Select(mark => mark.Kind).Distinct().Order();
        SmokeChecks.ExpectEqual(string.Join(",", kinds), "Station,Wreck", "what the map marks before any reading");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(Bay.Story.Map.Visible, false, "whether the ring map closes on its key");

        var generator = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var world = StoryShelf.WorldOf(generator);
        Bay.Berth.DockSeed(world.Hosts.Single(host => host.Held.Any(held => held.Id == Fragment)).Spot.Seed);
        await SmokeChecks.PhysicsFrames(tree, 5);

        var ship = Bay.Berth.Fitting.Docked!.Ship;
        var terminal = ship.Parts.Single(part => part.Look == LogTerminal && part.Papers.Contains(Fragment));
        var middle = terminal.Center.ToGodot();
        await BaySmoke.LookFrom(Bay, middle + new Vector3(0, 0, -1.5f), middle);
        var read = Bay.Story.Log.Read.Select(fragment => fragment.Id);
        SmokeChecks.ExpectEqual(read.Contains(Fragment), true, "whether the terminal was read");

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        var places = Bay.Story.Map.Marks.Where(mark => mark.Kind == MapMarkKind.Place).Select(mark => mark.Label);
        SmokeChecks.ExpectEqual(string.Join(",", places), "Old salvage beacon", "the places marked after reading");
        SmokeChecks.Pass(this);
    }
}

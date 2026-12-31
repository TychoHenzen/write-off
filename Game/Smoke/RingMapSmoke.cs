using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the story as a player meets it. The ring map opens as a panel over the whole viewport with the
/// station and the wrecks and no place. Aiming at the log terminal of the wreck that holds the crew message about the
/// pods reads it, and the map then marks the place, where an anchor wreck waits. The shuttle that flies by that wreck
/// shows on the map, and its status line names the place.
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
        var spawn = Bay.Player.GlobalPosition;
        await MapOpens(tree);
        await ReadPodsMessage(tree);
        Bay.Player.GlobalPosition = spawn;
        await FlyByBeacon(tree);
        SmokeChecks.Pass(this);
    }

    private async Task MapOpens(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(Bay.Story.Map.Visible, true, "whether the ring map opens on its key");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "whether the map owns gameplay input");
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Visible, false, "whether the help shows over the map");
        var screen = GetViewport().GetVisibleRect().Size;
        SmokeChecks.ExpectEqual(Bay.Story.Map.Size, screen, "the map's size against the screen");
        var kinds = Bay.Story.Map.Marks.Select(mark => mark.Kind).Distinct().Order();
        SmokeChecks.ExpectEqual(string.Join(",", kinds), "Station,Wreck", "what the map marks before any reading");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(Bay.Story.Map.Visible, false, "whether the ring map closes on its key");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "whether gameplay owns input after the map");
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Visible, false, "whether the controls sheet stays hidden after the map");
    }

    // Aiming at the terminal that holds the crew message reads it, and the map then marks the place it names.
    private async Task ReadPodsMessage(SceneTree tree)
    {
        var generator = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var world = StoryShelf.WorldOf(generator);
        Bay.Berth.DockSeed(world.Hosts.Single(host => host.Held.Any(held => held.Id == Fragment)).Spot.Seed);
        await SmokeChecks.PhysicsFrames(tree, 5);

        var terminal = Bay.Berth.Fitting.Docked!.Ship.Parts.Single(part => part.Papers.Contains(Fragment));
        SmokeChecks.ExpectEqual(terminal.Look, LogTerminal, "the look of the part that holds the crew message");
        var middle = terminal.Center.ToGodot();
        await BaySmoke.LookFrom(Bay, middle + new Vector3(0, 0, -1.5f), middle);
        SmokeChecks.ExpectEqual(Bay.Story.Log.Read.Count, 0, "how many fragments the dead terminal gave");
        StoryDevKeys.Power(Bay, terminal.Id);
        await SmokeChecks.PhysicsFrames(tree, 5);
        var read = Bay.Story.Log.Read.Select(fragment => fragment.Id);
        SmokeChecks.ExpectEqual(read.Contains(Fragment), true, "whether the powered terminal was read");

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        var places = Bay.Story.Map.Marks.Where(mark => mark.Kind == MapMarkKind.Place).Select(mark => mark.Label);
        SmokeChecks.ExpectEqual(string.Join(",", places), "Old salvage beacon", "the places marked after reading");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
    }

    private async Task FlyByBeacon(SceneTree tree)
    {
        var craft = Bay.GetNode<ShuttleCraft>("Shuttle");
        var ring = Bay.GetNode<Node3D>("Ring");
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var beacon = Bay.Story.World.Story.AnchorOf("beacon").Spot.Position.ToGodot();
        var at = ring.GlobalPosition + beacon;
        craft.Place(at + new Vector3(40, 0, 0), at, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 5);
        var status = Bay.GetNode<ShuttleHud>("ShuttleHud").Status.Text;
        SmokeChecks.ExpectEqual(status.EndsWith("near Old salvage beacon"), true, "the status line by the beacon");

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        var shuttle = Bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Shuttle);
        var place = Bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Place);
        SmokeChecks.ExpectBelow((shuttle.At - place.At).Length(), 50, "how far the shuttle lies from the beacon");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        await RingMapAdriftCheck.ExpectTakenWreckLeaves(Bay);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
    }
}

using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Story;

/// <summary>
/// The debug build's inputs that set the story up for a capture or a smoke check: they have no key, and the help never
/// lists them. They read the pods message and the beacon's ledger, build the world again from story seed 2, dock the
/// wreck that holds a fragment of the note and face the log terminal that shows it.
/// </summary>
public static class StoryDevKeys
{
    /// <summary>The fragment the world-seed inputs dock and show: the previous owner's first note.</summary>
    public const string Note = "note-1";

    private const string LogTerminal = "log-terminal";
    private const float ReadingDistance = 1.2f;

    // The words of a screen hang this far below the label's origin, so the player looks that far down to centre them.
    private const float WordsDrop = 0.35f;

    /// <summary>Adds the inputs of the debug build under <paramref name="desk"/>.</summary>
    public static void AddTo(StoryDesk desk, BreakingBay bay)
    {
        DevKey.AddTo(desk, "dev_read_pods_away", () => desk.Read(["pods-away"]));
        DevKey.AddTo(desk, "dev_read_beacon_ledger", () => desk.Read(["beacon-ledger"]));
        DevKey.AddTo(desk, "dev_story_seed_2", () => Reseed(desk, bay, 2));
        DevKey.AddTo(desk, "dev_dock_note_wreck", () => bay.Berth.DockSeed(WreckOf(desk)));
        DevKey.AddTo(desk, "dev_face_note_terminal", () => Face(bay));
    }

    /// <summary>Builds the world again from <paramref name="worldSeed"/>, as a new game of that seed would.</summary>
    public static void Reseed(StoryDesk desk, BreakingBay bay, int worldSeed)
    {
        bay.Berth.Yard.Reseed(worldSeed);
        desk.Reset(bay.Berth.Yard.World);
    }

    /// <summary>The seed of the wreck that holds <see cref="Note"/> in the desk's world.</summary>
    public static int WreckOf(StoryDesk desk) =>
        desk.World.Hosts.Single(host => host.Held.Any(held => held.Id == Note)).Spot.Seed;

    // The player stands in front of the screen that shows the note, facing the middle of its words.
    private static void Face(BreakingBay bay)
    {
        var terminal = bay.Ship.Graph.Parts.First(part => part.Look == LogTerminal && part.Papers.Contains(Note));
        var mesh = PartNodes.MeshOf(bay.Ship.Bodies.Of(terminal.Id), terminal.Id);
        var screen = mesh.GetChildren().OfType<Label3D>().Single();
        var middle = bay.Ship.ToLocal(screen.GlobalPosition) - new Vector3(0, WordsDrop, 0);
        var eye = bay.Ship.ToGlobal(middle + new Vector3(0, 0, -ReadingDistance));
        Teleport.Body(bay.Player, new Transform3D(Basis.Identity, eye));
        bay.Player.Velocity = Vector3.Zero;
        bay.Player.LookAt(bay.Ship.ToGlobal(middle));
    }
}

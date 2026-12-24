using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the story's debug inputs. One docks the wreck that holds the first note and faces its log
/// terminal, which shows nothing until another input plugs a power cell in. Another builds the world again from story
/// seed 2, and the same inputs then dock another wreck whose terminal shows the same words.
/// </summary>
public partial class StoryWorldSmoke : Node
{
    private const string LogTerminal = "log-terminal";
    private const string Words = "That's the fourth Halvorsen with the same signature on the dump tag.";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var (firstSeed, first) = await NoteWreck(tree);
        await SmokeChecks.Tap(tree, "dev_story_seed_2");
        var (secondSeed, second) = await NoteWreck(tree);

        SmokeChecks.ExpectEqual(first.Contains(Words), true, "the words of the first note under seed 1");
        SmokeChecks.ExpectEqual(NoteOf(second), NoteOf(first), "the words of the first note under seed 2");
        SmokeChecks.ExpectEqual(secondSeed != firstSeed, true, "whether the note sits in another wreck under seed 2");
        SmokeChecks.Pass(this);
    }

    // The screen lists the wreck's own records, which differ from wreck to wreck, and then its notes, each a paragraph.
    private static string NoteOf(string screen) =>
        screen.Split("\n\n").First(paragraph => paragraph.Contains(Words, StringComparison.Ordinal));

    // Docks the wreck that holds the first note, faces its terminal and reads what the screen shows.
    private async Task<(int Seed, string Text)> NoteWreck(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_dock_note_wreck");
        await SmokeChecks.Tap(tree, "dev_face_note_terminal");
        var terminal = Bay.Ship.Graph.Parts.First(part =>
            part.Look == LogTerminal && part.Papers.Contains(StoryDevKeys.Note));
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(terminal.Id), terminal.Id);
        var screen = mesh.GetChildren().OfType<Label3D>().Single();
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), false, "whether the dead screen shows");
        await SmokeChecks.Tap(tree, "dev_power_note_terminal");
        SmokeChecks.ExpectEqual(screen.IsVisibleInTree(), true, "whether the powered screen shows");
        return (Bay.Berth.Fitting.Docked!.Seed, screen.Text);
    }
}

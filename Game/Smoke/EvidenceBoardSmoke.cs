using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the evidence board in the real bay. The player looks up close at the log terminal and the crew's
/// photo of the first hauler, and then at the manifest of another: the board shows two groups named after the two
/// ships, and the corkboard draws a card for each item. They aim at the photo and press use, aim at the manifest and
/// press use, and a string runs between the two. They save, and loading the save into a fresh game brings back the
/// groups and the string.
/// </summary>
public partial class EvidenceBoardSmoke : Node
{
    private const int FirstShip = 1;
    private const int SecondShip = 3;
    private const int SettleFrames = 5;

    private PinString _drawn;
    private int _pins;

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"write-off-board-{Guid.NewGuid():N}");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var loads = new SaveLoads(this, _folder, Bay);
        SaveLoads.Desk(Bay).Folder = _folder;
        SmokeChecks.ExpectEqual(Bay.Board.Pins.Count, 0, "the pins before the player has found anything");
        await Find(tree);
        await Link(tree);
        await BoardBracketChecks.HangOnTheRock(Bay);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        var loaded = await loads.InAFreshGame();
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        ExpectBoard(loaded.Board, "the board after loading");
        SmokeChecks.ExpectEqual(loaded.Board.Strings.Single(), _drawn, "the string after loading");
        var last = new PinId(_pins - 1);
        SmokeChecks.ExpectEqual(BoardLooks.Card(loaded, last).Pin, last, "the last card drawn after loading");
        Directory.Delete(_folder, true);
        SmokeChecks.Pass(this);
    }

    private async Task Find(SceneTree tree)
    {
        await BoardFindChecks.TerminalDarkThenPowered(Bay);
        await BoardLooks.Over(Bay, part => part.Look == "bunk" && part.Evidence.Count > 0);
        _pins = Bay.Board.Pins.Count;
        SmokeChecks.ExpectAbove(_pins, 1, "the pins after the terminal and the crew's photo");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Text.StartsWith("Pinned to the board"), true, "the notice of a find");
        Bay.Berth.DockSeed(SecondShip);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await BoardLooks.Over(Bay, part => part.Look == "crate" && part.Evidence.Count > 0);
        _pins++;
        ExpectBoard(Bay.Board, "the board after the second ship's manifest");
    }

    private async Task Link(SceneTree tree)
    {
        var photo = Bay.Board.Pins.Single(pin => pin.Words.StartsWith("PHOTO")).Id;
        var manifest = Bay.Board.Pins.Single(pin => pin.Words.StartsWith("MANIFEST")).Id;
        await BoardLooks.Before(Bay, photo);
        await SmokeChecks.Tap(tree, "use_tool");
        SmokeChecks.ExpectEqual(Bay.Board.Held, photo, "the pin in hand after aiming at the photo and pressing use");
        await BoardLooks.Before(Bay, manifest);
        await SmokeChecks.Tap(tree, "use_tool");
        _drawn = Bay.Board.Strings.Single();
        SmokeChecks.ExpectEqual(_drawn, new PinString(photo, manifest), "the string drawn");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
    }

    private void ExpectBoard(EvidenceBoard board, string what)
    {
        SmokeChecks.ExpectEqual(board.Groups.Count, 2, $"the groups on {what}");
        BoardFindChecks.ExpectNames(board, FirstShip, SecondShip);
        SmokeChecks.ExpectEqual(board.Pins.Count, _pins, $"the pins on {what}");
        SmokeChecks.ExpectEqual(board.Groups[1].Pins.Count, 1, $"the second ship's pins on {what}");
    }
}

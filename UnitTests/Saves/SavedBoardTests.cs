using System.Text.Json.Nodes;
using WriteOff.Core.Saves;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SavedBoardTests
{
    private static readonly DateTime Noon = new(2026, 12, 21, 12, 0, 5, 250);

    [Fact]
    [Trait("Example", "E5")]
    public static void Read_ASaveWithAStringBetweenTwoPins_HoldsTheSameBoard()
    {
        var board = new EvidenceBoard();
        board.Find(new PinShip("seed 1", "A"), ["PHOTO\ncrew"]);
        board.Find(new PinShip("seed 2", "B"), ["MANIFEST\ncrates"]);
        board.Use(new PinId(0));
        board.Use(new PinId(1));
        var game = Worked.Game(Noon, 3) with { Board = board.Saved() };

        var read = SaveFiles.Read(SaveJson.Write(game), "test");

        var loaded = EvidenceBoard.From(read.Board);
        Assert.Equal(board.Pins, loaded.Pins);
        Assert.Equal([new PinString(new PinId(0), new PinId(1))], loaded.Strings);
    }

    [Fact]
    public static void Read_ASaveFromBeforeTheBoard_HoldsAnEmptyBoard()
    {
        var json = JsonNode.Parse(SaveJson.Write(Worked.Game(Noon, 3)))!.AsObject();
        json.Remove(nameof(SavedGame.Board));

        var read = SaveFiles.Read(json.ToJsonString(), "old.json");

        Assert.Empty(read.Board.Pins);
        Assert.Empty(read.Board.Strings);
    }

    [Fact]
    public static void Read_ASaveWhoseStringEndsOnNoPin_IsRefusedNamingTheFile()
    {
        var board = new SavedBoard { Strings = [new PinString(new PinId(0), new PinId(1))] };
        var damaged = SaveJson.Write(Worked.Game(Noon, 3) with { Board = board });

        var refused = Assert.Throws<InvalidDataException>(() => SaveFiles.Read(damaged, "bad.json"));

        Assert.Contains("bad.json", refused.Message, StringComparison.Ordinal);
        Assert.Contains("string end 0", refused.Message, StringComparison.Ordinal);
    }
}

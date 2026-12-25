using WriteOff.Core.Saves;
using WriteOff.Core.Story;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class EvidenceBoardLoadTests
{
    private static readonly PinShip First = new("seed 1", "Halvorsen Yards, early, 42 m");
    private static readonly PinShip Second = new("seed 3", "Halvorsen Yards, early, 42 m");

    [Fact]
    [Trait("Example", "E5")]
    public static void From_ASavedBoard_KeepsThePinsGroupsAndStrings()
    {
        var board = Board();
        board.Use(new PinId(0));
        board.Use(new PinId(2));

        var loaded = EvidenceBoard.From(SaveJson.Read<SavedBoard>(SaveJson.Write(board.Saved()), "test"));

        Assert.Equal(board.Pins, loaded.Pins);
        Assert.Equal(board.Strings, loaded.Strings);
        Assert.Equal(board.Groups.Select(g => g.Ship), loaded.Groups.Select(g => g.Ship));
    }

    [Fact]
    public static void From_ASavedBoardWithAPickedUpPin_LeavesNoPinInHand()
    {
        var board = Board();
        board.Use(new PinId(0));

        var loaded = EvidenceBoard.From(board.Saved());

        Assert.Null(loaded.Held);
    }

    [Fact]
    public static void From_AStringToAPinThatIsNotThere_FailsNamingTheEnd()
    {
        var saved = Board().Saved() with { Strings = [new PinString(new PinId(0), new PinId(9))] };

        var thrown = Assert.Throws<InvalidDataException>(() => EvidenceBoard.From(saved));

        Assert.Contains("string end 9", thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void From_PinsOutOfOrder_FailsNamingThePin()
    {
        var pins = Board().Pins;
        var saved = new SavedBoard { Pins = [pins[1], pins[0]] };

        var thrown = Assert.Throws<InvalidDataException>(() => EvidenceBoard.From(saved));

        Assert.Contains("pin 1", thrown.Message, StringComparison.Ordinal);
    }

    private static EvidenceBoard Board()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\na", "PHOTO\nb"]);
        board.Find(Second, ["MANIFEST\nc"]);
        return board;
    }
}

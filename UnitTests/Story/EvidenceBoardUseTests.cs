using WriteOff.Core.Story;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class EvidenceBoardUseTests
{
    private static readonly PinShip First = new("seed 1", "Halvorsen Yards, early, 42 m");
    private static readonly PinShip Second = new("seed 3", "Halvorsen Yards, early, 42 m");

    [Fact]
    [Trait("Example", "E5")]
    public static void Use_APinThenAnother_DrawsAStringBetweenThem()
    {
        var board = Board();

        var first = board.Use(new PinId(0));
        var drawn = board.Use(new PinId(2));

        Assert.Null(first);
        Assert.Equal(new PinString(new PinId(0), new PinId(2)), drawn);
        Assert.Equal([drawn!.Value], board.Strings);
        Assert.Null(board.Held);
    }

    [Fact]
    public static void Use_APinOnceThenItAgain_PutsItDownWithoutAString()
    {
        var board = Board();
        board.Use(new PinId(1));

        var drawn = board.Use(new PinId(1));

        Assert.Null(drawn);
        Assert.Null(board.Held);
        Assert.Empty(board.Strings);
    }

    [Fact]
    public static void Use_APinOnce_HoldsIt()
    {
        var board = Board();

        board.Use(new PinId(1));

        Assert.Equal(new PinId(1), board.Held);
    }

    [Fact]
    public static void Use_TheSameTwoPinsInTheOtherOrder_DrawsNoSecondString()
    {
        var board = Board();
        board.Use(new PinId(0));
        board.Use(new PinId(1));
        board.Use(new PinId(1));

        var again = board.Use(new PinId(0));

        Assert.Null(again);
        Assert.Single(board.Strings);
    }

    private static EvidenceBoard Board()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\na", "PHOTO\nb"]);
        board.Find(Second, ["MANIFEST\nc"]);
        return board;
    }
}

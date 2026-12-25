using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class BoardLayoutTests
{
    private static readonly BoardTunables Tunables = DataFile.Load<BoardTunables>("board.json");

    [Fact]
    public static void Spread_NoShip_GivesTheMinimumCorkAndNothingOnIt()
    {
        var spread = BoardLayout.Spread(new EvidenceBoard().Groups, Tunables);

        Assert.Empty(spread.Pins);
        Assert.Empty(spread.Headings);
        Assert.Equal(
            (Tunables.MinColumns * Tunables.ColumnWidth) + (2 * Tunables.Margin),
            spread.Size.X,
            precision: 4);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Spread_TwoShips_GivesEachItsOwnColumnWithItsNameOverItsPins()
    {
        var spread = BoardLayout.Spread(Two().Groups, Tunables);

        var firstColumn = spread.Pins.Where(placed => placed.Pin.Ship.Origin == "seed 1").ToList();
        var secondColumn = spread.Pins.Where(placed => placed.Pin.Ship.Origin == "seed 2").ToList();

        Assert.All(firstColumn, placed => Assert.Equal(spread.Headings[0].At.X, placed.At.X));
        Assert.All(secondColumn, placed => Assert.Equal(spread.Headings[1].At.X, placed.At.X));
        Assert.True(spread.Headings[0].At.X < spread.Headings[1].At.X);
        Assert.All(spread.Pins, placed => Assert.True(placed.At.Y < spread.Headings[0].At.Y));
    }

    [Fact]
    public static void Spread_ShipsWithManyPins_NeverLetTwoCardsOverlap()
    {
        var board = new EvidenceBoard();
        foreach (var seed in Enumerable.Range(1, 5))
        {
            board.Find(new PinShip($"seed {seed}", "A"), Enumerable.Range(0, 4).Select(at => $"LOG\n{at}"));
        }

        var spread = BoardLayout.Spread(board.Groups, Tunables);

        var cards = spread.Pins.Select(placed => placed.At).ToList();
        Assert.All(cards, at => Assert.Equal(1, cards.Count(other => Near(at, other))));
    }

    [Fact]
    public static void Spread_ManyShipsAndPins_KeepsEveryCardInsideTheCork()
    {
        var board = new EvidenceBoard();
        foreach (var seed in Enumerable.Range(1, 6))
        {
            board.Find(new PinShip($"seed {seed}", "A"), Enumerable.Range(0, 5).Select(at => $"LOG\n{at}"));
        }

        var spread = BoardLayout.Spread(board.Groups, Tunables);

        Assert.All(spread.Pins, placed =>
        {
            Assert.InRange(Math.Abs(placed.At.X) + (Tunables.CardWidth / 2), 0, spread.Size.X / 2);
            Assert.InRange(Math.Abs(placed.At.Y) + (Tunables.CardHeight / 2), 0, spread.Size.Y / 2);
        });
    }

    [Fact]
    public static void CardOf_APinOnTheBoard_GivesItsCardsMiddle()
    {
        var spread = BoardLayout.Spread(Two().Groups, Tunables);

        Assert.Equal(spread.Pins[2].At, spread.CardOf(new PinId(2)));
    }

    [Fact]
    public static void CardOf_APinNotOnTheBoard_Fails()
    {
        var spread = BoardLayout.Spread(Two().Groups, Tunables);

        Assert.Throws<InvalidOperationException>(() => spread.CardOf(new PinId(9)));
    }

    private static bool Near(System.Numerics.Vector2 a, System.Numerics.Vector2 b) =>
        Math.Abs(a.X - b.X) < Tunables.CardWidth && Math.Abs(a.Y - b.Y) < Tunables.CardHeight;

    private static EvidenceBoard Two()
    {
        var board = new EvidenceBoard();
        board.Find(new PinShip("seed 1", "A"), ["LOG\na", "PHOTO\nb"]);
        board.Find(new PinShip("seed 2", "B"), ["MANIFEST\nc"]);
        return board;
    }
}

using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

/// <summary>The cork grows taller, never wider than its cap, as more ships are found, and names each column.</summary>
public sealed class BoardLayoutBandsTests
{
    private static readonly BoardTunables Tunables = DataFile.Load<BoardTunables>("board.json");

    [Fact]
    [Trait("Example", "E5")]
    public static void Spread_ManyShips_KeepsTheCorkWithinTheWidthCap()
    {
        var capped = (Tunables.MaxColumns * Tunables.ColumnWidth) + (2 * Tunables.Margin);

        Assert.Equal(capped, BoardLayout.Spread(Ships(20).Groups, Tunables).Size.X, precision: 4);
        Assert.Equal(capped, BoardLayout.Spread(Ships(Tunables.MaxColumns + 1).Groups, Tunables).Size.X, precision: 4);
    }

    [Fact]
    public static void Spread_ShipsPastTheCap_StartANewBandBelowTheLast()
    {
        var spread = BoardLayout.Spread(Ships(Tunables.MaxColumns + 1).Groups, Tunables);

        var last = spread.Headings[Tunables.MaxColumns];
        Assert.Equal(spread.Headings[0].At.X, last.At.X, precision: 4);
        Assert.True(last.At.Y < spread.Pins[Tunables.MaxColumns - 1].At.Y);
    }

    [Fact]
    public static void Spread_TwentyShips_NeverLetTwoCardsOverlapOrLeaveTheCork()
    {
        var spread = BoardLayout.Spread(Ships(20).Groups, Tunables);

        var cards = spread.Pins.Select(placed => placed.At).ToList();
        Assert.All(cards, at =>
        {
            Assert.Equal(1, cards.Count(other => Math.Abs(at.X - other.X) < Tunables.CardWidth
                && Math.Abs(at.Y - other.Y) < Tunables.CardHeight));
            Assert.InRange(Math.Abs(at.X) + (Tunables.CardWidth / 2), 0, spread.Size.X / 2);
            Assert.InRange(Math.Abs(at.Y) + (Tunables.CardHeight / 2), 0, spread.Size.Y / 2);
        });
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Spread_EachGroup_TitlesItsColumnWithTheShipsName()
    {
        var board = Ships(8);

        var titles = BoardLayout.Spread(board.Groups, Tunables).Headings.Select(heading => heading.Title);

        Assert.Equal(board.Groups.Select(group => group.Ship.Name), titles);
    }

    private static EvidenceBoard Ships(int count)
    {
        var board = new EvidenceBoard();
        foreach (var seed in Enumerable.Range(1, count))
        {
            board.Find(new PinShip($"seed {seed}", $"Maker {seed}, early, 40 m"), ["LOG\na", "PHOTO\nb"]);
        }

        return board;
    }
}

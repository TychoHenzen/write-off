using WriteOff.Core.Story;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class EvidenceBoardFindTests
{
    private static readonly PinShip First = new("seed 1", "Halvorsen Yards, early, 42 m");
    private static readonly PinShip Second = new("seed 3", "Halvorsen Yards, early, 42 m");

    [Fact]
    [Trait("Example", "E5")]
    public static void Groups_ALogAndAPhotoOnOneShipAndAManifestOnAnother_GiveTwoGroupsNamedAfterTheShips()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\nfire", "PHOTO\ncrew"]);
        board.Find(new PinShip("seed 2", "Meridian Kinetic, middle, 30 m"), ["MANIFEST\ncrates"]);

        var groups = board.Groups;

        var names = groups.Select(group => group.Ship.Name);
        Assert.Equal(["Halvorsen Yards, early, 42 m", "Meridian Kinetic, middle, 30 m"], names);
        Assert.Equal(["LOG\nfire", "PHOTO\ncrew"], groups[0].Pins.Select(pin => pin.Words));
        Assert.Equal(["MANIFEST\ncrates"], groups[1].Pins.Select(pin => pin.Words));
    }

    [Fact]
    public static void Groups_TwoShipsWithTheSameNameplate_GiveAGroupEach()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\na"]);
        board.Find(Second, ["LOG\nb"]);

        Assert.Equal(2, board.Groups.Count);
    }

    [Fact]
    public static void Find_TheSameItemTwice_PinsItOnce()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\na"]);

        var again = board.Find(First, ["LOG\na", "LOG\nb"]);

        Assert.Equal(["LOG\nb"], again.Select(pin => pin.Words));
        Assert.Equal(2, board.Pins.Count);
    }

    [Fact]
    public static void Find_TheSameWordsOnAnotherShip_PinsThemAgain()
    {
        var board = new EvidenceBoard();
        board.Find(First, ["LOG\na"]);

        var added = board.Find(Second, ["LOG\na"]);

        Assert.Single(added);
    }
}

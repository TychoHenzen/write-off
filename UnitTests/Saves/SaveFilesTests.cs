using WriteOff.Core.Saves;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SaveFilesTests
{
    private static readonly DateTime Noon = new(2026, 12, 21, 12, 0, 5, 250);

    [Fact]
    [Trait("Example", "E19")]
    public static void Read_AWrittenSave_HoldsTheSameGame()
    {
        var game = Worked.Game(Noon, 3);

        var read = SaveFiles.Read(SaveJson.Write(game), "test");

        Assert.Equal(SaveJson.Write(game), SaveJson.Write(read));
        Assert.Equal(game.Bay.Pieces[0].Body, read.Bay.Pieces[0].Body);
        Assert.Equal(game.Station.Day.Stored, read.Station.Day.Stored);
    }

    [Fact]
    public static void Read_AWrittenSave_KeepsTheModulesTheStationBuilt()
    {
        var game = Worked.Game(Noon, 3);
        var day = game.Station.Day with { Modules = ["water_recycler"] };
        var built = game with { Station = game.Station with { Day = day } };

        var read = SaveFiles.Read(SaveJson.Write(built), "test");

        Assert.Equal(["water_recycler"], read.Station.Day.Modules);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Read_ASaveOfAWorld_KeepsItsSeed()
    {
        var game = Worked.Game(Noon, 3) with { WorldSeed = 48213 };

        var read = SaveFiles.Read(SaveJson.Write(game), "test");

        Assert.Equal(48213, read.WorldSeed);
    }

    [Fact]
    public static void Read_ASaveMadeBeforeTheSeedWasKept_HoldsNoWorldSeed()
    {
        var read = SaveFiles.Read(SaveJson.Write(Worked.Game(Noon, 3)), "test");

        Assert.Null(read.WorldSeed);
    }

    [Theory]
    [InlineData("not a save")]
    [InlineData("null")]
    [InlineData("{}")]
    public static void Read_ATextThatIsNoSave_IsRefused(string text) =>
        Assert.Throws<InvalidDataException>(() => SaveFiles.Read(text, "test"));

    [Fact]
    public static void Read_ASaveOfAnotherVersion_IsRefused()
    {
        var old = SaveJson.Write(Worked.Game(Noon, 1) with { Version = SavedGame.CurrentVersion + 1 });

        var refused = Assert.Throws<InvalidDataException>(() => SaveFiles.Read(old, "old.json"));

        Assert.Contains("old.json", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void NameOf_ASave_CarriesItsTimeAndDay()
    {
        var name = SaveFiles.NameOf(Worked.Game(Noon, 3), []);

        Assert.Equal("20261221-120005250-day3.json", name);
    }

    [Fact]
    public static void NameOf_ASecondSaveInTheSameMillisecond_KeepsBoth()
    {
        var game = Worked.Game(Noon, 3);
        var first = Path.Combine("saves", SaveFiles.NameOf(game, []));

        var second = SaveFiles.NameOf(game, [first]);

        Assert.Equal("20261221-120005250-day3-2.json", second);
    }

    [Fact]
    [Trait("Example", "E19")]
    public static void Slots_OfAFolder_ListsEverySaveNewestFirst()
    {
        string[] files = ["20261221-120005250-day3.json", "20261222-080000000-day4.json", "notes.txt"];

        var slots = SaveFiles.Slots(files);

        Assert.Equal([4, 3], slots.Select(slot => slot.Day));
        Assert.Equal("Day 4, saved 2026-12-22 08:00:00", slots[0].Label);
        Assert.Equal(files[0], slots[1].Path);
    }

    [Theory]
    [InlineData("20261399-120005250-day3.json")]
    [InlineData("save.json")]
    public static void Slots_AFileWithNoSaveName_IsLeftOut(string file) => Assert.Empty(SaveFiles.Slots([file]));
}

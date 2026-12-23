using WriteOff.Core.Saves;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

/// <summary>What a save keeps of the shredder: the one built and its switch, and the metal it sent to the bins.</summary>
public sealed class SavedShredderTests
{
    private static readonly ShipRecord Unchanged = ShipRecord.Between(Worked.Made, Worked.Made);

    [Fact]
    public static void SavedStation_WrittenAndRead_KeepsTheBuiltShredderAndItsSwitch()
    {
        var day = Trading.FirstDay() with { Modules = [ShredderTunables.Id], ShredderOn = false };
        var saved = new SavedStation
        {
            Day = day,
            Tired = new TirednessState { TiredSeconds = 0, WaveSeconds = 0 },
            SuitAirSeconds = 0,
        };

        var read = SaveJson.Read<SavedStation>(SaveJson.Write(saved), "test");

        Assert.Equal([ShredderTunables.Id], read.Day.Modules);
        Assert.False(read.Day.ShredderOn);
        Assert.False(read.Day.ShredderRuns);
    }

    [Fact]
    public static void SavedBay_WrittenAndRead_KeepsWhatTheShredderSentToTheBins()
    {
        var shredded = new ShreddedBin[] { new("ferrous", new(54, 3.44)), new("light_alloy", new(32, 5.2)) };

        var read = SaveJson.Read<SavedBay>(SaveJson.Write(Bay(shredded)), "test");

        Assert.Equal(shredded, read.Shredded);
    }

    [Fact]
    public static void SavedBay_ASaveFromBeforeTheShredder_HoldsNothingForTheBins()
    {
        var old = SaveJson.Write(Bay([])).Replace(",\"Shredded\":[]", "", StringComparison.Ordinal);

        Assert.DoesNotContain("Shredded", old, StringComparison.Ordinal);
        Assert.Empty(SaveJson.Read<SavedBay>(old, "test").Shredded);
    }

    private static SavedBay Bay(IReadOnlyList<ShreddedBin> shredded) => new()
    {
        Ship = new SavedShip { File = "hauler.json", Readout = "" },
        NextSeed = 1,
        Changes = Unchanged,
        Clamped = [],
        Pieces = [],
        Flattened = [],
        Tanks = [],
        Shredded = shredded,
    };
}

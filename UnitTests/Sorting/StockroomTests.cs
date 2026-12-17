using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Sorting;
public sealed class StockroomTests
{
    [Fact]
    public static void Plus_LotsOfOneChannelAndGrade_AreAddedTogether()
    {
        var first = Stockroom.Empty.Plus([new StockLot("copper", Grade.A, 10)]);

        var room = first.Plus([new StockLot("copper", Grade.A, 5)]);

        Assert.Equal([new StockLot("copper", Grade.A, 15)], room.Lots);
    }

    [Fact]
    public static void Plus_OtherGradesAndChannels_StayApartInChannelThenGradeOrder()
    {
        StockLot[] lots =
        [
            new("parts", null, 4),
            new("copper", Grade.B, 3),
            new("copper", Grade.A, 2),
            new("ferrous", Grade.A, 1),
        ];

        var room = Stockroom.Empty.Plus(lots);

        Assert.Equal(["copper", "copper", "ferrous", "parts"], room.Lots.Select(lot => lot.Channel));
        Assert.Equal([Grade.A, Grade.B], room.Lots.Take(2).Select(lot => lot.Grade));
    }

    [Fact]
    public static void Plus_AnEmptyLot_IsLeftOut() =>
        Assert.True(Stockroom.Empty.Plus([new StockLot("copper", Grade.A, 0)]).IsEmpty);

    [Fact]
    public static void Name_GradedAndUngradedLots_SayTheirChannelAndGrade()
    {
        Assert.Equal("light alloy, grade B", new StockLot("light_alloy", Grade.B, 1).Name);
        Assert.Equal("mixed scrap", new StockLot("mixed_scrap", null, 1).Name);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void LinesAt_BinOfAStoredStream_SaysWhatIsInStoreAndItsGrade()
    {
        var room = Stockroom.Empty.Plus([new StockLot("ferrous", Grade.B, 391), new StockLot("parts", null, 5)]);

        Assert.Equal(["In store: 391 kg, grade B"], room.LinesAt(Drops.FerrousBin));
        Assert.Equal(["In store: 5 kg"], room.LinesAt(Drops.Rack));
        Assert.Empty(room.LinesAt(Drops.AlloyBin));
        Assert.Empty(room.LinesAt(Drops.Bench));
    }
}

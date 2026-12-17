using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The sign over a bin, the chute and the tank farm, <see cref="DropReport.SignWith"/>, with stock.</summary>
public sealed class DropReportTests
{
    private static readonly StockLot Plate = new("ferrous", Grade.A, 300);

    [Fact]
    [Trait("Example", "E18")]
    public static void SignWith_BinWithStoredPlates_SaysWhatIsInStoreInsteadOfEmpty()
    {
        var bin = BinReport.Of(Drops.FerrousBin, new BinContents { Pieces = [] }, Pricing.Terms);

        var sign = bin.SignWith(Stockroom.Empty.Plus([Plate]));

        Assert.Equal("Ferrous bin\nIn store: 300 kg, grade A", sign);
    }

    [Fact]
    public static void SignWith_BinWhoseStoreHoldsAnotherStream_StillSaysEmpty()
    {
        var bin = BinReport.Of(Drops.AlloyBin, new BinContents { Pieces = [] }, Pricing.Terms);

        Assert.Equal("Light alloy bin\nEmpty", bin.SignWith(Stockroom.Empty.Plus([Plate])));
    }

    [Fact]
    public static void SignWith_BinHoldingPiecesAndStock_KeepsTheReadoutAndAddsTheStore()
    {
        var contents = new BinContents { Pieces = [Drops.Lump("hull", 0, 50)] };
        var bin = BinReport.Of(Drops.AlloyBin, contents, Pricing.Terms);
        var stored = Stockroom.Empty.Plus([new StockLot("light_alloy", Grade.B, 20)]);

        var lines = bin.SignWith(stored).Split('\n');

        Assert.Equal(bin.Text.Split('\n').Append("In store: 20 kg, grade B"), lines);
    }

    [Fact]
    public static void SignWith_ChuteAndTankFarmWithStock_DoNotSayEmpty()
    {
        var stored = Stockroom.Empty.Plus([new StockLot("mixed_scrap", null, 12), new StockLot("fluids", null, 8)]);
        var chute = ChuteReport.Of(Drops.Chute, [], Pricing.List);
        var tanks = TankReport.Of(Drops.TankFarm, [], Pricing.List);

        Assert.Equal("Mixed chute\nIn store: 12 kg", chute.SignWith(stored));
        Assert.Equal("Tank farm\nIn store: 8 kg", tanks.SignWith(stored));
    }
}

using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class LedgerReadoutTests
{
    [Fact]
    public static void Of_Ledger_ShowsCreditsFuelAndStoredStock()
    {
        var stock = Stockroom.Empty.Plus([Trading.Ferrous(Grade.A, 391)]);

        var lines = LedgerReadout.Of(Trading.FirstDay() with { Stock = stock }).Split('\n');

        Assert.Equal(["Credits 100 cr", "Fuel 200 kg", "Stock in store 391 kg"], lines);
    }
}

using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The lines the supplies panel adds for the ledger: credits, fuel and the stock in store.</summary>
public static class LedgerReadout
{
    /// <summary>One line each for the credits, the shuttle fuel and the sorted stock waiting for the Tender.</summary>
    public static string Of(StationDay today)
    {
        string[] lines =
        [
            Wording.Invariant($"Credits {today.Credits:#,0} cr"),
            Wording.Invariant($"Fuel {today.Stored.FuelKg:#,0} kg"),
            Wording.Invariant($"Stock in store {today.Stock.Lots.Sum(lot => lot.Kilograms):#,0} kg"),
        ];
        return string.Join('\n', lines);
    }
}

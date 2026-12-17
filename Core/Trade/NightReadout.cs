using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The night screen: the day's number and its one headline number, the days of runway.</summary>
public static class NightReadout
{
    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway first, then the credits, the stock waiting for the
    /// Tender and when the Tender calls next.
    /// </summary>
    public static string Of(StationDay today, int runway, TradeTunables trade)
    {
        var next = trade.NextCall(today.Number);
        string[] lines =
        [
            Wording.Invariant($"Night, day {today.Number}"),
            $"Runway: {Wording.Counted(runway, "day")}",
            Wording.Invariant($"Credits: {today.Credits:#,0} cr"),
            Wording.Invariant($"Stock waiting for the Tender: {today.Stock.Lots.Sum(lot => lot.Kilograms):#,0} kg"),
            next == today.Number ? "The Tender called today" : Wording.Invariant($"The Tender calls on day {next}"),
        ];
        return string.Join('\n', lines);
    }
}

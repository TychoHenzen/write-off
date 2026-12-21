using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The night screen: its one headline number, the days of runway, and the small lines of the day.</summary>
public static class NightReadout
{
    /// <summary>The night screen's headline: the <paramref name="runway"/> in days, shown large and alone.</summary>
    public static string Headline(int runway) => $"Runway: {Wording.Counted(runway, "day")}";

    /// <summary>
    /// The lines of the night screen of <paramref name="today"/> that go below the headline: the day, the credits, the
    /// stock waiting for the Tender and when the Tender calls next.
    /// </summary>
    public static string Of(StationDay today, TradeTunables trade)
    {
        var next = trade.NextCall(today.Number);
        string[] lines =
        [
            Wording.Invariant($"Night, day {today.Number}"),
            Wording.Invariant($"Credits: {today.Credits:#,0} cr"),
            Wording.Invariant($"Stock waiting for the Tender: {today.Stock.Lots.Sum(lot => lot.Kilograms):#,0} kg"),
            next == today.Number ? "The Tender called today" : Wording.Invariant($"The Tender calls on day {next}"),
        ];
        return string.Join('\n', lines);
    }
}

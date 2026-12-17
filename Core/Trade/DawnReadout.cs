using WriteOff.Core.Readouts;
namespace WriteOff.Core.Trade;
/// <summary>The dawn screen: the day's number, whether the Tender calls, and the price relay's board.</summary>
public static class DawnReadout
{
    /// <summary>The dawn of <paramref name="board"/>'s day, with the Tender's next call and the day's prices.</summary>
    public static string Of(PriceBoard board, TradeTunables trade)
    {
        var next = trade.NextCall(board.Day);
        var call = next == board.Day ? "The Tender calls today" : Wording.Invariant($"The Tender calls on day {next}");
        return string.Join('\n', Wording.Invariant($"Dawn, day {board.Day}"), call, board.Text);
    }
}

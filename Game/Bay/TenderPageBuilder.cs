using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>Builds the Tender's stock page and its available actions.</summary>
internal sealed class TenderPageBuilder(TradeTunables trade, ControlBindings controls, ContractBook contracts)
{
    private readonly PriceRelay _relay = new(trade);

    public PriceBoard Board(StationDay today) => _relay.Board(today.Number, today.Sales);

    public PageText Of(StationDay today, IEnumerable<StockLot> inBay, HazmatBuyer buyer)
    {
        var board = Board(today);
        var stock = today.Stock.Plus(inBay);
        var hasHazmat = stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);
        var saleStock = trade.Hazmat.ForBuyer(stock, buyer);
        var text = TenderReadout.Of(today, saleStock, board)
            .Replace("Selling all of it pays", "Market value before contracts", System.StringComparison.Ordinal);
        var selected = hasHazmat ? $" (hazmat buyer: {HazmatTerms.BuyerName(buyer)})" : string.Empty;
        var delivery = contracts.Deliver(today, saleStock);
        var contractPayout = delivery.Filled.Sum(offer => offer.Pays);
        var marketRemainder = delivery.Remaining.Lots.Sum(board.Worth);
        var quote = $"Settlement: Contract payout: {contractPayout:#,0} cr; " +
            $"market remainder: {marketRemainder:#,0} cr; " +
            $"total: {contractPayout + marketRemainder:#,0} cr";
        var contractLines = Joined(contracts.Lines(today), quote);
        var body = $"{Joined(text + selected, contractLines)}\n\n{Hints(stock)}";
        return PageText.Plain(body) with
        {
            Actions = Actions(stock),
            Cards = TenderCardBuilder.ForTender(text + selected, contractLines, buyer),
        };
    }

    private static IReadOnlyList<PageAction> Actions(Stockroom stock)
    {
        var hasHazmat = stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);
        var actions = new List<PageAction>
        {
            new(UiActions.TenderSell, "Sell stock", hasHazmat || !stock.IsEmpty),
            new(UiActions.OpenSupplies, "Supplies"),
            new(UiActions.OpenCatalogue, "Modules"),
        };
        if (hasHazmat)
        {
            actions.AddRange([new(UiActions.SupplyLeft, "Previous buyer"), new(UiActions.SupplyRight, "Next buyer")]);
        }

        actions.Add(new(UiActions.ClosePage, "Close"));
        return actions;
    }

    private string Hints(Stockroom stock) =>
        HasHazmat(stock)
            ? $"{TenderHints()}   {Keys(UiActions.SupplyLeft)}/{Keys(UiActions.SupplyRight)}: hazmat buyer"
            : TenderHints();

    private static bool HasHazmat(Stockroom stock) =>
        stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);

    private string TenderHints() =>
        $"{Hint(UiActions.TenderSell, "sell it all")}   {Hint(UiActions.OpenSupplies, "the supply screen")}   " +
        Hint(UiActions.OpenCatalogue, "the catalogue");

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
}

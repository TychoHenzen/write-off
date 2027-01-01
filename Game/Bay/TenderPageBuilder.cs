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
    public PageText Of(StationDay today, IEnumerable<StockLot> inBay, HazmatBuyer buyer, PriceBoard board)
    {
        var stock = today.Stock.Plus(inBay);
        var hasHazmat = stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);
        var text = TenderReadout.Of(today, trade.Hazmat.ForBuyer(stock, buyer), board);
        var selected = hasHazmat ? $" (hazmat buyer: {HazmatTerms.BuyerName(buyer)})" : string.Empty;
        var contractLines = contracts.Lines(today);
        var body = $"{Joined(text + selected, contractLines)}\n\n{Hints(hasHazmat)}";
        return PageText.Plain(body) with
        {
            Actions = Actions(stock, hasHazmat),
            Cards = TenderCardBuilder.ForTender(text, contractLines, buyer, hasHazmat),
        };
    }

    private static IReadOnlyList<PageAction> Actions(Stockroom stock, bool hasHazmat)
    {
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

    private string Hints(bool hasHazmat) =>
        hasHazmat
            ? $"{TenderHints()}   {Keys(UiActions.SupplyLeft)}/{Keys(UiActions.SupplyRight)}: hazmat buyer"
            : TenderHints();

    private string TenderHints() =>
        $"{Hint(UiActions.TenderSell, "sell it all")}   {Hint(UiActions.OpenSupplies, "the supply screen")}   " +
        Hint(UiActions.OpenCatalogue, "the catalogue");

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
}

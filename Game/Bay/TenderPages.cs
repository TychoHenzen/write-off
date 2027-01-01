using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>The Tender's stock, supplies, and module views.</summary>
public sealed class TenderPages(TradeTunables trade, Catalogue catalogue, ControlBindings controls)
{
    private readonly PriceRelay _relay = new(trade);
    private readonly ContractBook _contracts = new(trade);

    public PriceBoard Board(StationDay today) => _relay.Board(today.Number, today.Sales);

    public PageText Tender(StationDay today, IEnumerable<StockLot> inBay, HazmatBuyer buyer)
    {
        var stock = today.Stock.Plus(inBay);
        var hasHazmat = stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);
        var text = TenderReadout.Of(today, trade.Hazmat.ForBuyer(stock, buyer), Board(today));
        var selected = hasHazmat ? $" (hazmat buyer: {HazmatTerms.BuyerName(buyer)})" : "";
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
        var hints = hasHazmat ? TenderHintsWithHazmat() : TenderHints();
        return PageText.Plain($"{Joined(text + selected, _contracts.Lines(today))}\n\n{hints}") with
        {
            Actions = actions,
        };
    }

    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        var text = new SupplyScreen(catalogue.Use(today)).Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{SupplyHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous need"), new(UiActions.SupplyDown, "Next need"),
                new(UiActions.SupplyLeft, "Previous option"), new(UiActions.SupplyRight, "Next option"),
                new(UiActions.BuySupply, "Buy selected"), new(UiActions.ClosePage, "Cancel")],
        };
    }

    public PageText Catalogue(StationDay today, int cursor)
    {
        var text = catalogue.Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{CatalogueHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous module"), new(UiActions.SupplyDown, "Next module"),
                new(UiActions.BuySupply, "Build selected"), new(UiActions.ClosePage, "Cancel")],
        };
    }

    private string TenderHintsWithHazmat() =>
        $"{TenderHints()}   {Keys(UiActions.SupplyLeft)}/{Keys(UiActions.SupplyRight)}: hazmat buyer";

    private string TenderHints()
    {
        return $"{Hint(UiActions.TenderSell, "sell it all")}   {Hint(UiActions.OpenSupplies, "the supply screen")}   " +
            Hint(UiActions.OpenCatalogue, "the catalogue");
    }

    private static string SupplyHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: need   " +
        $"{Keys(UiActions.SupplyLeft, bindings)}, {Keys(UiActions.SupplyRight, bindings)}: option   " +
        $"{Hint(UiActions.BuySupply, "buy it", bindings)}   {Hint(UiActions.OpenSupplies, "done", bindings)}";

    private static string CatalogueHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: module   " +
        $"{Hint(UiActions.BuySupply, "build it", bindings)}   {Hint(UiActions.OpenCatalogue, "done", bindings)}";

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);
    private static string Hint(StringName action, string what, ControlBindings bindings) =>
        string.Concat(Keys(action, bindings), ": ", what);
    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));
    private static string Keys(StringName action, ControlBindings bindings) =>
        InputBindings.Describe(bindings.Actions.First(binding => binding.Action == action.ToString()));
}

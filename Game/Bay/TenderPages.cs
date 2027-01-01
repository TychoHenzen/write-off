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
    private readonly TenderPageBuilder _tender = new(trade, controls, new ContractBook(trade));

    public PriceBoard Board(StationDay today) => _relay.Board(today.Number, today.Sales);

    public PageText Tender(StationDay today, IEnumerable<StockLot> inBay, HazmatBuyer buyer)
        => _tender.Of(today, inBay, buyer, Board(today));

    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        var text = new SupplyScreen(catalogue.Use(today)).Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{SupplyHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous need"), new(UiActions.SupplyDown, "Next need"),
                new(UiActions.SupplyLeft, "Previous option"), new(UiActions.SupplyRight, "Next option"),
                new(UiActions.BuySupply, "Buy selected"), new(UiActions.OpenSupplies, "Cancel")],
            Cards = TenderCardBuilder.Supplies(text),
        };
    }

    public PageText Catalogue(StationDay today, int cursor)
    {
        var text = catalogue.Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{CatalogueHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous module"), new(UiActions.SupplyDown, "Next module"),
                new(UiActions.BuySupply, "Build selected"), new(UiActions.OpenCatalogue, "Cancel")],
            Cards = TenderCardBuilder.Catalogue(text),
        };
    }

    private static string SupplyHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: need   " +
        $"{Keys(UiActions.SupplyLeft, bindings)}, {Keys(UiActions.SupplyRight, bindings)}: option   " +
        $"{Hint(UiActions.BuySupply, "buy it", bindings)}   {Hint(UiActions.OpenSupplies, "done", bindings)}";

    private static string CatalogueHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: module   " +
        $"{Hint(UiActions.BuySupply, "build it", bindings)}   {Hint(UiActions.OpenCatalogue, "done", bindings)}";

    private static string Hint(StringName action, string what, ControlBindings bindings) =>
        string.Concat(Keys(action, bindings), ": ", what);

    private static string Keys(StringName action, ControlBindings bindings) =>
        InputBindings.Describe(bindings.Actions.First(binding => binding.Action == action.ToString()));
}

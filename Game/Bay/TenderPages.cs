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
        var hints = hasHazmat ? TenderHintsWithHazmat(controls) : TenderHints();
        var body = $"{Joined(text + selected, _contracts.Lines(today))}\n\n{hints}";
        var cards = CardsOfLines(Joined(text, _contracts.Lines(today)).Split('\n').Skip(1)).ToList();
        if (hasHazmat)
        {
            cards.Add(new PageCard("Hazmat buyer", HazmatTerms.BuyerName(buyer), true));
        }

        return PageText.Plain(body) with
        {
            Actions = actions,
            Cards = WithCredits(cards, text.Split('\n')[0]),
        };
    }

    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        var text = new SupplyScreen(catalogue.Use(today)).Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{SupplyHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous need"), new(UiActions.SupplyDown, "Next need"),
                new(UiActions.SupplyLeft, "Previous option"), new(UiActions.SupplyRight, "Next option"),
                new(UiActions.BuySupply, "Buy selected"), new(UiActions.OpenSupplies, "Cancel")],
            Cards = SupplyCards(text),
        };
    }

    public PageText Catalogue(StationDay today, int cursor)
    {
        var text = catalogue.Of(today, Board(today), cursor);
        return PageText.Plain($"{text}\n\n{CatalogueHints(controls)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous module"), new(UiActions.SupplyDown, "Next module"),
                new(UiActions.BuySupply, "Build selected"), new(UiActions.OpenCatalogue, "Cancel")],
            Cards = WithCredits(CatalogueCards(text), text.Split('\n')[0]),
        };
    }

    private static IReadOnlyList<PageCard> SupplyCards(string text)
    {
        var lines = text.Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
        var cards = lines.Skip(2).Chunk(2)
            .Select(pair => Card(pair[0], string.Join('\n', pair.Skip(1))))
            .ToArray();
        return WithCredits(cards, lines[0]);
    }

    private static IReadOnlyList<PageCard> WithCredits(IReadOnlyList<PageCard> cards, string heading)
    {
        var credits = heading.Split("Credits: ", System.StringSplitOptions.None)[1];
        var result = cards.ToArray();
        result[0] = result[0] with { Details = $"Credits: {credits}\n{result[0].Details}" };
        return result;
    }

    private static IReadOnlyList<PageCard> CardsOfLines(IEnumerable<string> lines) =>
        [.. lines.Where(line => line.Length > 0).Select(line => Card(line, string.Empty))];

    private static IReadOnlyList<PageCard> CatalogueCards(string text)
    {
        var cards = new List<PageCard>();
        foreach (var line in text.Split('\n').Skip(2).Where(line => line.Length > 0))
        {
            if (line.StartsWith(' '))
            {
                var previous = cards[^1];
                cards[^1] = previous with { Details = $"{previous.Details}\n{line.Trim()}" };
                continue;
            }

            cards.Add(Card(line, string.Empty));
        }

        return cards;
    }

    private static PageCard Card(string line, string details)
    {
        var selected = line.StartsWith('[');
        var divider = line.IndexOf(':');
        return divider < 0
            ? new PageCard(line, details, selected)
            : new PageCard(line[..divider].Trim('[', ' '),
                string.Join('\n', new[] { line[(divider + 1)..].TrimEnd(']'), details }.Where(value => value.Length > 0)),
                selected);
    }

    private static string TenderHintsWithHazmat(ControlBindings bindings) =>
        $"{TenderHints(bindings)}   {Keys(UiActions.SupplyLeft, bindings)}/" +
        $"{Keys(UiActions.SupplyRight, bindings)}: hazmat buyer";

    private string TenderHints() => TenderHints(controls);

    private static string TenderHints(ControlBindings bindings)
    {
        return $"{Hint(UiActions.TenderSell, "sell it all", bindings)}   " +
            $"{Hint(UiActions.OpenSupplies, "the supply screen", bindings)}   " +
            Hint(UiActions.OpenCatalogue, "the catalogue", bindings);
    }

    private static string SupplyHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: need   " +
        $"{Keys(UiActions.SupplyLeft, bindings)}, {Keys(UiActions.SupplyRight, bindings)}: option   " +
        $"{Hint(UiActions.BuySupply, "buy it", bindings)}   {Hint(UiActions.OpenSupplies, "done", bindings)}";

    private static string CatalogueHints(ControlBindings bindings) =>
        $"{Keys(UiActions.SupplyUp, bindings)}, {Keys(UiActions.SupplyDown, bindings)}: module   " +
        $"{Hint(UiActions.BuySupply, "build it", bindings)}   {Hint(UiActions.OpenCatalogue, "done", bindings)}";

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
    private static string Hint(StringName action, string what, ControlBindings bindings) =>
        string.Concat(Keys(action, bindings), ": ", what);
    private static string Keys(StringName action, ControlBindings bindings) =>
        InputBindings.Describe(bindings.Actions.First(binding => binding.Action == action.ToString()));
}

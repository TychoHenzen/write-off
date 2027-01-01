using System.Collections.Generic;
using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>Turns Tender and catalogue readouts into grouped cards with selected options marked.</summary>
internal static class TenderCardBuilder
{
    public static IReadOnlyList<PageCard> ForTender(string text, string contracts, string quote, HazmatBuyer buyer)
    {
        var cards = Lines(Join(text, contracts).Split('\n').Skip(1)).ToList();
        cards.Add(new PageCard("Settlement", quote));
        if (text.Contains("(hazmat buyer:", System.StringComparison.Ordinal))
        {
            cards.Add(new PageCard("Hazmat buyer", HazmatTerms.BuyerName(buyer), true));
        }

        return WithCredits(cards, text.Split('\n')[0]);
    }

    public static IReadOnlyList<PageCard> Supplies(string text)
    {
        var lines = text.Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
        var cards = lines.Skip(2).Chunk(2)
            .Select(pair => SupplyCard(pair[0], pair[1].Replace("   ", "\n")))
            .ToArray();
        return WithCredits(cards, lines[0]);
    }

    private static PageCard SupplyCard(string need, string options) =>
        Card(need, options) with { Selected = options.Contains('[') };

    public static IReadOnlyList<PageCard> Catalogue(string text) =>
        WithCredits(CatalogueRows(text), text.Split('\n')[0]);

    private static IReadOnlyList<PageCard> CatalogueRows(string text)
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

    private static IReadOnlyList<PageCard> WithCredits(IReadOnlyList<PageCard> cards, string heading)
    {
        var credits = heading.Split("Credits: ", System.StringSplitOptions.None)[1];
        var result = cards.ToArray();
        result[0] = result[0] with { Details = $"Credits: {credits}\n{result[0].Details}" };
        return result;
    }

    private static IReadOnlyList<PageCard> Lines(IEnumerable<string> lines) =>
        [.. lines.Where(line => line.Length > 0).Select(line => Card(line, string.Empty))];

    private static PageCard Card(string line, string details)
    {
        var selected = line.StartsWith('[');
        var divider = line.IndexOf(':');
        if (divider < 0)
        {
            return new PageCard(line, details, selected);
        }

        var heading = line[..divider].Trim('[', ' ');
        var detail = line[(divider + 1)..].TrimEnd(']');
        return new PageCard(heading, Join(detail, details), selected);
    }

    private static string Join(params string[] values) =>
        string.Join('\n', values.Where(value => value.Length > 0));
}

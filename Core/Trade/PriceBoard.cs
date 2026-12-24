using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>One day's prices as the price relay reports them: what each buyer pays, what the Tender charges.</summary>
public sealed record PriceBoard
{
    /// <summary>The day the prices are for.</summary>
    public required int Day { get; init; }

    public required GradePrices Grades { get; init; }

    /// <summary>The buyer of each channel, with the day's price.</summary>
    public required IReadOnlyList<BuyerRate> Buyers { get; init; }

    /// <summary>The Tender's options for every need, with the day's prices.</summary>
    public required IReadOnlyList<SupplyRate> Supplies { get; init; }

    /// <summary>The needs the Tender sells for, in the order the supply screen lists them.</summary>
    public IReadOnlyList<SupplyKind> Needs => [.. Supplies.Select(supply => supply.Supply).Distinct()];

    /// <summary>The board's text: each buyer's price per kg, what each grade pays, and the Tender's options.</summary>
    public string Text =>
        string.Join(
            '\n',
            Buyers.Select(Line)
                .Append(Wording.Invariant($"Grades pay A {Grades.A:0%}, B {Grades.B:0%}, C {Grades.C:0%}"))
                .Concat(TenderLines())
                .Prepend(Wording.Invariant($"Price board, day {Day}")));

    /// <summary>The buyer of <paramref name="channel"/> with the day's price.</summary>
    /// <exception cref="InvalidOperationException">No buyer takes the channel.</exception>
    public BuyerRate BuyerOf(string channel) => Buyers.Single(buyer => buyer.Channel == channel);

    /// <summary>The Tender's options for <paramref name="kind"/>, the standard one first.</summary>
    public IReadOnlyList<SupplyRate> OptionsOf(SupplyKind kind) =>
        [.. Supplies.Where(supply => supply.Supply == kind)];

    /// <summary>What the buyer pays for <paramref name="lot"/>, in credits.</summary>
    public double Worth(StockLot lot) =>
        lot.Offer ?? (BuyerOf(lot.Channel).Price * Grades.Of(lot.Grade) * lot.Kilograms);

    /// <summary>The name of the buyer of <paramref name="lot"/>.</summary>
    public string BuyerNameOf(StockLot lot) => lot.Offer is null ? BuyerOf(lot.Channel).Buyer : "the broker";

    private static string Line(BuyerRate buyer) =>
        Wording.Invariant(
            $"{Wording.Capitalised(buyer.Channel.Replace('_', ' '))}: {buyer.Buyer} {buyer.Price:0.00} cr/kg")
            + Flooding(buyer);

    // A price that flooding took no whole percent off needs no word.
    private static string Flooding(BuyerRate buyer) =>
        buyer.Flooded < 0.005 ? string.Empty : Wording.Invariant($" (flooded, down {buyer.Flooded:0%})");

    // Food has its own line, and the other needs share one line between two, so the dawn's page stays on the screen.
    private IEnumerable<string> TenderLines()
    {
        var rest = Needs.Skip(1).Select(Priced).Chunk(2).Select(pair => string.Join("   ", pair));
        var standard = OptionsOf(Needs[0])[0];
        var first = SupplyNeed.Of(Needs[0]);
        var goods = $"{first.Amount(standard.Pack)} of {Wording.Words(Needs[0])}";
        return rest.Prepend($"Tender sells {goods}: {Prices(Needs[0], option => option.Name)}");
    }

    private string Priced(SupplyKind kind)
    {
        var need = SupplyNeed.Of(kind);
        // The call stands outside the string, where the quality scanner can see that it reads this board.
        var prices = this.Prices(kind, option => need.Amount(option.Pack));
        return $"{need.Label}: {prices}";
    }

    private string Prices(SupplyKind kind, Func<SupplyRate, string> label) =>
        string.Join(", ", OptionsOf(kind).Select(option => Wording.Invariant($"{label(option)} {option.Price:0.0}")))
            + " cr";
}

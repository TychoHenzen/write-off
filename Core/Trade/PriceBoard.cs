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

    /// <summary>The Tender's pack of each supply, with the day's price.</summary>
    public required IReadOnlyList<SupplyRate> Supplies { get; init; }

    /// <summary>The board's text: each buyer's price per kg, what each grade pays, and the Tender's packs.</summary>
    public string Text =>
        string.Join(
            '\n',
            Buyers.Select(Line)
                .Append(Wording.Invariant($"Grades pay A {Grades.A:0%}, B {Grades.B:0%}, C {Grades.C:0%}"))
                .Concat(Supplies.Select(Line))
                .Prepend(Wording.Invariant($"Price board, day {Day}")));

    /// <summary>The buyer of <paramref name="channel"/> with the day's price.</summary>
    /// <exception cref="InvalidOperationException">No buyer takes the channel.</exception>
    public BuyerRate BuyerOf(string channel) => Buyers.Single(buyer => buyer.Channel == channel);

    /// <summary>The Tender's pack of <paramref name="kind"/> with the day's price.</summary>
    public SupplyRate PackOf(SupplyKind kind) => Supplies.Single(supply => supply.Supply == kind);

    /// <summary>What the buyer pays for <paramref name="lot"/>, in credits.</summary>
    public double Worth(StockLot lot) => BuyerOf(lot.Channel).Price * Grades.Of(lot.Grade) * lot.Kilograms;

    private static string Line(BuyerRate buyer) =>
        Wording.Invariant(
            $"{Wording.Capitalised(buyer.Channel.Replace('_', ' '))}: {buyer.Buyer} {buyer.Price:0.00} cr/kg");

    private static string Line(SupplyRate supply)
    {
        var goods = $"{Unit(supply.Supply)} {Wording.Words(supply.Supply)}";
        return Wording.Invariant($"Tender sells {supply.Pack:#,0.##} {goods} for {supply.Price:0.0} cr");
    }

    private static string Unit(SupplyKind kind) =>
        kind switch
        {
            SupplyKind.Food => "kcal of",
            SupplyKind.Water => "L of",
            _ => "kg of",
        };
}

namespace WriteOff.Core.Trade;
/// <summary>The one buyer of a channel of sorted stock, and what it pays.</summary>
public sealed record BuyerRate
{
    /// <summary>The channel: a material stream's id, <c>parts</c>, <c>fluids</c> or <c>mixed_scrap</c>.</summary>
    public required string Channel { get; init; }

    /// <summary>The buyer's name, such as the Foundry co-op.</summary>
    public required string Buyer { get; init; }

    /// <summary>What a kilogram of grade A stock pays, in credits.</summary>
    public required double Price { get; init; }

    /// <summary>The share of the price that flooding the buyer has taken off today, from 0 to 1.</summary>
    public double Flooded { get; init; }
}

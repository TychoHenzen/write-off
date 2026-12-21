using System.Numerics;
using WriteOff.Core.Geometry;
namespace WriteOff.Core.Trade;
/// <summary>The station's price relay: it reports each day's prices, which drift a little from day to day.</summary>
public sealed class PriceRelay(TradeTunables tunables)
{
    /// <summary>The prices of <paramref name="day"/>. The same day always gives the same prices.</summary>
    public PriceBoard Board(int day) =>
        new()
        {
            Day = day,
            Grades = tunables.GradePrices,
            Buyers = [.. tunables.Buyers.Select((buyer, at) => buyer with { Price = Drifted(buyer.Price, day, at) })],
            // The Tender's packs take the lines -1, -2 and on, apart from the buyers'.
            Supplies = [.. tunables.Supplies.Select((pack, at) => pack with { Price = Drifted(pack.Price, day, ~at) })],
        };

    // Each price walks on its own line of the noise: the day along x and the item along y.
    private double Drifted(double price, int day, int item) =>
        price * (1 + (tunables.Drift * ValueNoise.At(new Vector3(day, item, 0), tunables.DriftSeed)));
}

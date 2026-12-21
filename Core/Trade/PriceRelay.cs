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
            // Each need takes a line of its own, -1, -2 and on, apart from the buyers'. Its options share the line, so
            // a day never makes a bulk pack dearer per unit than a small one.
            Supplies = [.. tunables.Supplies.Select(pack => Priced(pack, day))],
        };

    private SupplyRate Priced(SupplyRate pack, int day) =>
        pack with { Price = Drifted(pack.Price, day, ~(int)pack.Supply) };

    // Each price walks on its own line of the noise: the day along x and the item along y.
    private double Drifted(double price, int day, int item) =>
        price * (1 + (tunables.Drift * ValueNoise.At(new Vector3(day, item, 0), tunables.DriftSeed)));
}

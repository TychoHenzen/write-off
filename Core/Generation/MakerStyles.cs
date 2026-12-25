using System.Numerics;

namespace WriteOff.Core.Generation;

/// <summary>Picks which maker built the ship of a seed.</summary>
internal static class MakerStyles
{
    // The noise point the era of a Corvane ship reads, apart from every other seeded roll: the point (0, row, 0).
    private const int EraRow = 15;

    private const int Cycle = 8;

    private static readonly MakerStyle Halvorsen = new HalvorsenStyle();

    private static readonly MakerStyle Meridian = new MeridianStyle();

    private static readonly MakerStyle SatoBrandt = new SatoBrandtStyle();

    // ASSUMPTION: of every eight seeds, the fourth gives a Corvane ship and the sixth a Sato-Brandt one, and the rest
    // keep the old rule that an odd seed gives Halvorsen and an even seed Meridian, because nothing yet says how a
    // seed picks its maker and this leaves the first few seeds as they were.
    public static MakerStyle Of(int seed) => Math.Abs(seed % Cycle) switch
    {
        4 => Corvane(seed),
        6 => SatoBrandt,
        _ => int.IsOddInteger(seed) ? Halvorsen : Meridian,
    };

    /// <summary>The style of <paramref name="maker"/>, which a module of another maker's is built in.</summary>
    public static MakerStyle Named(ShipMaker maker) => maker switch
    {
        ShipMaker.HalvorsenYards => Halvorsen,
        ShipMaker.MeridianKinetic => Meridian,
        ShipMaker.SatoBrandt => SatoBrandt,
        _ => new CorvaneStyle(ShipEra.Early),
    };

    // ASSUMPTION: Corvane builds from the early era into the middle one, so a seed picks one of the two.
    private static CorvaneStyle Corvane(int seed) =>
        new(SeedRoll.Below(2, seed, new Vector3(0, EraRow, 0)) == 0 ? ShipEra.Early : ShipEra.Middle);
}

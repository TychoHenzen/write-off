using WriteOff.Core.Generation;
using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipStatsTests
{
    [Theory]
    [Trait("Example", "E1")]
    [InlineData(ShipMaker.HalvorsenYards, ShipEra.Early, "Halvorsen Yards, early, 52 m")]
    [InlineData(ShipMaker.MeridianKinetic, ShipEra.Middle, "Meridian Kinetic, middle, 52 m")]
    public static void Nameplate_Ship_SaysMakerEraAndWholeMetres(ShipMaker maker, ShipEra era, string nameplate)
    {
        var stats = new ShipStats
        {
            Role = ShipRole.Hauler,
            Length = 51.6f,
            Maker = maker,
            Era = era,
            FrameMaterial = Streams.Ferrous,
            PlateMaterial = new Material("light_alloy"),
        };

        Assert.Equal(nameplate, stats.Nameplate);
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void TitleOfSeed_Ship_NamesTheSeedBeforeTheNameplate()
    {
        var stats = ShipGenerator.Generate(5).Stats;

        Assert.Equal("Seed 5: Halvorsen Yards, early, 55 m", stats.TitleOfSeed(5));
    }
}

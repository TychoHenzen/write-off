using WriteOff.Core.Field;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Field;

public sealed class FieldNoticesTests
{
    [Fact]
    [Trait("Example", "E18")]
    public static void TooFarNotice_AShuttleOutOfReach_GivesTheDistanceAndTheReach()
    {
        var notice = FieldWrecks.Field.TooFarNotice(300);

        Assert.Equal("The wreck is 300 m away. Strip it from within 120 m", notice);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void TowableNotice_AWreckTheBeamTakes_SendsThePlayerToTheBeam()
    {
        Assert.Contains("tractor beam", FieldTunables.TowableNotice);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Unloaded_PartsAndPlates_SaysWhereEachKindWent()
    {
        var lots = new[]
        {
            new StockLot("parts", null, 140),
            new StockLot("parts", null, 60),
            new StockLot("light_alloy", Grade.A, 391),
        };

        var notice = CargoNet.Unloaded(lots);

        Assert.Equal("Unloaded the net, 591 kg: 2 parts to the parts rack, 1 plate to the bins", notice);
    }
}

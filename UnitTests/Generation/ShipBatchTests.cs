using System.Globalization;
using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipBatchTests
{
    // A top of 30,000 credits rejects every Meridian hauler, so seed 2 is rebuilt once into seed 3's Halvorsen hauler.
    private static readonly GeneratorTunables HalvorsenOnly =
        Hauled.Tunables with { Value = Hauled.Tunables.Value with { MaxValue = 30000 } };

    [Fact]
    [Trait("Example", "E10")]
    public static void Of_ShippedData_PreviewsTwelveSeedsFromTheFirstSeed()
    {
        var batch = ShipBatch.Of(Hauled.Tunables);

        Assert.Equal(Enumerable.Range(1, 12), batch.Select(entry => entry.Seed));
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Of_RebuiltSeed_LabelsSeedMakerEraLengthMassPartsValueAndRejects()
    {
        var built = Hauled.Definition(3);
        var mass = built.Parts.Sum(part =>
            part.Materials.Sum(material => material.Mass) + part.Fluids.Sum(fluid => fluid.Mass));
        var value = ShipInspection.Of(ShipGenerator.Generate(3), Hauled.Tunables).Value;

        var label = ShipBatch.Of(HalvorsenOnly)[1].Label;

        Assert.Equal(
            string.Create(
                CultureInfo.InvariantCulture,
                $"Seed 2\nHalvorsen Yards, early, 55 m\n{mass:N0} kg, {built.Parts.Count} parts\n{value:N0} cr, 1 rejected"),
            label);
    }
}

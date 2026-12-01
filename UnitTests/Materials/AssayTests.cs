using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class AssayTests
{
    [Fact]
    public static void Of_RepeatedMaterial_AddsItUp()
    {
        var assay = Assay.Of([Mass(Streams.Copper, 3), Mass(Streams.Polymer, 1), Mass(Streams.Copper, 4)], 0);

        Assert.Equal(7.0 / 8, assay.Purity(Streams.Copper), 9);
    }

    [Fact]
    public static void Total_WithContamination_CountsIt() =>
        Assert.Equal(12, Assay.Of([Mass(Streams.Ferrous, 10)], 2).Total);

    [Fact]
    public static void Purity_MaterialNotInTheLoad_Zero() =>
        Assert.Equal(0, Assay.Of([Mass(Streams.Ferrous, 10)], 0).Purity(Streams.Copper));

    [Fact]
    public static void MassOf_RepeatedMaterial_AddsItUp() =>
        Assert.Equal(7, Assay.Of([Mass(Streams.Copper, 3), Mass(Streams.Copper, 4)], 1).MassOf(Streams.Copper));

    [Fact]
    public static void MassOf_MaterialNotInTheLoad_Zero() =>
        Assert.Equal(0, Assay.Of([Mass(Streams.Ferrous, 10)], 0).MassOf(Streams.Copper));

    [Fact]
    public static void Materials_RepeatedMaterial_EachOnceInIdOrder() =>
        Assert.Equal(
            [Mass(Streams.Copper, 7), Mass(Streams.Polymer, 1)],
            Assay.Of([Mass(Streams.Polymer, 1), Mass(Streams.Copper, 3), Mass(Streams.Copper, 4)], 2).Materials);

    [Fact]
    public static void Main_TwoMaterials_TheHeavierOne() =>
        Assert.Equal(Streams.Polymer, Assay.Of([Mass(Streams.Copper, 1), Mass(Streams.Polymer, 2)], 0).Main);

    [Fact]
    public static void Main_TwoEqualMaterials_TheFirstById() =>
        Assert.Equal(Streams.Copper, Assay.Of([Mass(Streams.Polymer, 2), Mass(Streams.Copper, 2)], 0).Main);

    [Fact]
    public static void Main_NoMaterial_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Assay.Of([], 1).Main);

    private static MaterialMass Mass(Material material, double mass) =>
        MaterialMass.Of(material, mass);
}

using WriteOff.Core.Materials;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class AssayTests
{
    [Fact]
    public static void Of_RepeatedMaterial_AddsItUp()
    {
        var assay = Assay.Of([Mass(Material.Copper, 3), Mass(Material.Polymer, 1), Mass(Material.Copper, 4)], 0);

        Assert.Equal(7.0 / 8, assay.Purity(Material.Copper), 9);
    }

    [Fact]
    public static void Total_WithContamination_CountsIt() =>
        Assert.Equal(12, Assay.Of([Mass(Material.Ferrous, 10)], 2).Total);

    [Fact]
    public static void Purity_MaterialNotInTheLoad_Zero() =>
        Assert.Equal(0, Assay.Of([Mass(Material.Ferrous, 10)], 0).Purity(Material.Copper));

    [Fact]
    public static void Main_TwoMaterials_TheHeavierOne() =>
        Assert.Equal(Material.Polymer, Assay.Of([Mass(Material.Copper, 1), Mass(Material.Polymer, 2)], 0).Main);

    [Fact]
    public static void Main_TwoEqualMaterials_TheFirstInMaterialOrder() =>
        Assert.Equal(Material.Copper, Assay.Of([Mass(Material.Polymer, 2), Mass(Material.Copper, 2)], 0).Main);

    [Fact]
    public static void Main_NoMaterial_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Assay.Of([], 1).Main);

    private static MaterialMass Mass(Material material, double mass) =>
        new MaterialMass { Material = material, Mass = mass };
}

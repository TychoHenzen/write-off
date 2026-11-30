using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The material and fluid ids a data file writes, as the sorting file and ship files load them.</summary>
public sealed class SortingIdTests
{
    private const string Materials = "\"materials\": [\"ferrous\",";
    private const string Fluids = "\"fluids\": [\"fuel\",";

    [Fact]
    public static void Parse_BlankMaterialAndFluid_AsksForAnExampleOfEach()
    {
        var json = Shipped().Replace(Materials, "\"materials\": [\" \", \"ferrous\",", StringComparison.Ordinal)
            .Replace(Fluids, "\"fluids\": [\"\", \"fuel\",", StringComparison.Ordinal);

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<SortingRules>(json, "sorting.json"));

        Assert.Contains(
            "materials: a material must be a non-empty string, such as \"ferrous\"",
            error.Message,
            StringComparison.Ordinal);
        Assert.Contains(
            "fluids: a fluid must be a non-empty string, such as \"fuel\"", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Parse_NumberForAMaterial_FailsTheLoad()
    {
        var json = Shipped().Replace(Materials, "\"materials\": [3, \"ferrous\",", StringComparison.Ordinal);

        Assert.Throws<InvalidDataException>(() => TuningJson.Parse<SortingRules>(json, "sorting.json"));
    }

    [Fact]
    public static void Problems_PartOfABlankMaterial_NamesThePart()
    {
        var lamp = ShipFiles.Cube("lamp", [new MaterialMass { MaterialId = "", Mass = 2 }]);

        Assert.Equal(
            ["lamp.materials: a material must be a non-empty string, such as \"ferrous\""],
            ShipFiles.With([lamp], []).Problems());
    }

    [Fact]
    public static void Problems_TankOfAMissingFluid_NamesThePart()
    {
        var tank = Tanks.Tank with { Fluids = [new FluidMass { FluidId = null!, Mass = 5 }] };

        Assert.Equal(
            ["tank.fluids: a fluid must be a non-empty string, such as \"fuel\""],
            ShipFiles.With([tank], []).Problems());
    }

    // The shipped file, checked first to hold the lines the tests change.
    private static string Shipped()
    {
        var json = DataFile.Text("sorting.json");
        Assert.Contains(Materials, json, StringComparison.Ordinal);
        Assert.Contains(Fluids, json, StringComparison.Ordinal);
        return json;
    }
}

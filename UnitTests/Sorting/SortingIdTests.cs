using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The material and fluid ids a data file writes, as the sorting file and ship files load them.</summary>
public sealed class SortingIdTests
{
    private const string Grades = """ "grades": { "a": 0.98, "b": 0.9, "c": 0.75 } """;

    [Fact]
    public static void Parse_IdStrings_TheMaterialsAndFluids()
    {
        const string Json = $$"""{ "materials": ["copper"], "fluids": ["fuel"], {{Grades}} }""";

        var rules = TuningJson.Parse<SortingRules>(Json, "sorting.json");

        Assert.Equal([Streams.Copper], rules.Materials);
        Assert.Equal([Tanks.Fuel], rules.Fluids);
    }

    [Fact]
    public static void Parse_BlankMaterialAndFluid_AsksForAnExampleOfEach()
    {
        const string Json = $$"""{ "materials": ["copper", " "], "fluids": [""], {{Grades}} }""";

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<SortingRules>(Json, "sorting.json"));

        Assert.Equal(
            "sorting.json: materials: a material must be a non-empty string, such as \"ferrous\"; "
                + "fluids: a fluid must be a non-empty string, such as \"fuel\"",
            error.Message);
    }

    [Fact]
    public static void Parse_NumberForAMaterial_FailsTheLoad()
    {
        const string Json = $$"""{ "materials": [3], "fluids": [], {{Grades}} }""";

        Assert.Throws<InvalidDataException>(() => TuningJson.Parse<SortingRules>(Json, "sorting.json"));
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
}

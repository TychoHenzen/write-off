using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class MaterialTests
{
    [Fact]
    public static void Name_TwoWordId_LowerCaseWords() => Assert.Equal("insulation foam", Streams.InsulationFoam.Name);

    [Fact]
    public static void ToString_TheId() => Assert.Equal("light_alloy", Streams.LightAlloy.ToString());

    [Fact]
    public static void Json_IdString_ReadsTheMaterial() =>
        Assert.Equal(Streams.Copper, TuningJson.Parse<Load>("""{ "material": "copper" }""", "test.json").Material);

    [Theory]
    [InlineData("""{ "material": "" }""")]
    [InlineData("""{ "material": 3 }""")]
    public static void Json_NotANonEmptyString_FailsTheLoad(string json)
    {
        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<Load>(json, "test.json"));

        Assert.Contains("A material must be a non-empty string", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Json_Written_TheIdString() =>
        Assert.Equal("\"polymer\"", System.Text.Json.JsonSerializer.Serialize(Streams.Polymer));

    /// <summary>A data file holding one material, to read through the shipped JSON options.</summary>
    public sealed record Load : ITunables
    {
        public required Material Material { get; init; }

        public IEnumerable<string> Problems() => [];
    }
}

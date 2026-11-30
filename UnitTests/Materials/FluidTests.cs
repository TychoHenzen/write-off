using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class FluidTests
{
    [Fact]
    public static void Name_TwoWordId_LowerCaseWords() =>
        Assert.Equal("hydraulic oil", new Fluid("hydraulic_oil").Name);

    [Fact]
    public static void ToString_TheId() => Assert.Equal("fuel", Tanks.Fuel.ToString());

    [Fact]
    public static void Json_IdString_ReadsTheFluid() =>
        Assert.Equal(Tanks.Water, TuningJson.Parse<Load>("""{ "fluid": "water" }""", "test.json").Fluid);

    [Fact]
    public static void Json_EmptyId_FailsTheLoadWithAnExample()
    {
        const string Json = """{ "fluid": "" }""";

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<Load>(Json, "test.json"));

        Assert.Contains("A fluid must be a non-empty string, such as", error.Message, StringComparison.Ordinal);
        Assert.Contains("\"fuel\"", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Json_Written_TheIdString() =>
        Assert.Equal("\"water\"", System.Text.Json.JsonSerializer.Serialize(Tanks.Water));

    /// <summary>A data file holding one fluid, to read through the shipped JSON options.</summary>
    public sealed record Load : ITunables
    {
        public required Fluid Fluid { get; init; }

        public IEnumerable<string> Problems() => [];
    }
}

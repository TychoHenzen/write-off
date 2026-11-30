using System.Numerics;
using WriteOff.Core.Tuning;
using Xunit;

namespace WriteOff.UnitTests.Tuning;

public sealed class TuningJsonTests
{
    private const string Source = "sample.json";

    private enum SampleMode
    {
        Slow,
        QuickStart,
    }

    [Fact]
    public static void Parse_ValidFile_ReadsSnakeCaseNamesEnumsAndVectors()
    {
        var value = Parse("""{ "top_speed": 4.5, "mode": "quick_start", "offset": { "x": 1, "y": 0, "z": 2.5 } }""");

        var expected = new SampleTunables { TopSpeed = 4.5, Mode = SampleMode.QuickStart, Offset = new(1, 0, 2.5f) };
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("""{ "mode": "slow", "offset": {"x":1,"y":0,"z":0} }""", "top_speed")]
    [InlineData("""{ "top_sped": 2, "top_speed": 1, "mode": "slow", "offset": {"x":1,"y":0,"z":0} }""", "top_sped")]
    [InlineData("""{ "top_speed": 1, "mode": "fast", "offset": {"x":1,"y":0,"z":0} }""", "mode")]
    [InlineData("""{ "top_speed": 1, "mode": 0, "offset": {"x":1,"y":0,"z":0} }""", "mode")]
    [InlineData("""{ "top_speed": "one", "mode": "slow", "offset": {"x":1,"y":0,"z":0} }""", "top_speed")]
    [InlineData("""{ "top_speed": 1, "mode": "slow", "offset": {"x":1,"y":0} }""", "offset")]
    [InlineData("""{ "top_speed": 1, "mode": "slow", "offset": {"x":1,"y":0,"z":0,"w":0} }""", "offset")]
    [InlineData("""{ "top_speed": 1, "mode": "slow", "offset": [1, 0, 0] }""", "offset")]
    [InlineData("""{ "top_speed": 1, "mode": "slow", "offset": {"x":1,"y":0,"z":0} } // note""", "'/'")]
    public static void Parse_MissingUnknownOrMistypedValue_FailsNamingTheFileAndValue(string json, string name)
    {
        var error = Assert.Throws<InvalidDataException>(() => Parse(json));

        Assert.StartsWith("sample.json: ", error.Message, StringComparison.Ordinal);
        Assert.Contains(name, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Parse_NullDocument_FailsSayingSo()
    {
        var error = Assert.Throws<InvalidDataException>(() => Parse("null"));

        Assert.Equal("sample.json: the file holds null instead of an object.", error.Message);
    }

    [Fact]
    public static void Parse_UnusableValues_FailsWithEveryProblem()
    {
        var error = Assert.Throws<InvalidDataException>(
            () => Parse("""{ "top_speed": -1, "mode": "slow", "offset": { "x": 0, "y": 0, "z": 0 } }"""));

        Assert.Equal("sample.json: top_speed must be above 0, was -1; offset.x must be above 0, was 0", error.Message);
    }

    private static SampleTunables Parse(string json) => TuningJson.Parse<SampleTunables>(json, Source);

    private sealed record SampleTunables : ITunables
    {
        public required double TopSpeed { get; init; }

        public required SampleMode Mode { get; init; }

        public required Vector3 Offset { get; init; }

        public IEnumerable<string> Problems() =>
            TuningChecks.Positive("top_speed", TopSpeed).Concat(TuningChecks.Positive("offset.x", Offset.X));
    }
}

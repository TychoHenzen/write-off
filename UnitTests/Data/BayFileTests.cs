using WriteOff.Core.Bay;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped bay file fails to load, naming the value, when the capture zone or corridor is wrong.</summary>
public sealed class BayFileTests
{
    private const string Center = "  \"capture_zone_center\": { \"x\": 0, \"y\": 92, \"z\": -10 },\n";
    private const string Size = "  \"capture_zone_size\": { \"x\": 120, \"y\": 50, \"z\": 120 },\n";
    private const string Direction = "{ \"x\": 0, \"y\": 0.07, \"z\": -1 }";

    [Theory]
    [InlineData(Center, "capture_zone_center")]
    [InlineData(Size, "capture_zone_size")]
    [InlineData("    \"pairs\": 12,\n", "pairs")]
    [InlineData("    \"start\": 75,\n", "start")]
    [InlineData($"    \"direction\": {Direction},\n", "direction")]
    public static void Parse_MissingValue_FailsNamingIt(string find, string name) =>
        Assert.Contains(name, Broken(find, string.Empty), StringComparison.Ordinal);

    [Theory]
    [InlineData("\"y\": 50", "\"y\": 0", "capture_zone_size.y must be above 0")]
    [InlineData("\"start\": 75", "\"start\": 0", "approach.start must be above 0")]
    [InlineData("\"spacing\": 45", "\"spacing\": -1", "approach.spacing must be above 0")]
    [InlineData("\"pairs\": 12", "\"pairs\": -3", "approach.pairs must be above 0")]
    [InlineData("\"width\": 120", "\"width\": 0", "approach.width must be above 0")]
    [InlineData(Direction, "{ \"x\": 0, \"y\": 0, \"z\": 0 }", "approach.direction must point")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(problem, Broken(find, replace), StringComparison.Ordinal);

    private static string Broken(string find, string replace) =>
        DataFile.ProblemOf<BayLayout>("bay.json", new(find, replace));
}

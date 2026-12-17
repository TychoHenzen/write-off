using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped knocks file loads, and its numbers are the ones the design states.</summary>
public sealed class KnocksFileTests
{
    [Fact]
    public static void KnocksJson_Loads_OnePointPer100JoulesOfOneHundredth()
    {
        var knocks = DataFile.Load<KnockTunables>("knocks.json");

        Assert.Equal([100, 0.01], [knocks.JoulesPerPoint, knocks.Point]);
    }

    [Theory]
    [InlineData("\"joules_per_point\": 100", "\"joules_per_point\": 0", "joules_per_point must be above 0")]
    [InlineData("\"point\": 0.01", "\"point\": 0", "point must be above 0")]
    [InlineData("\"point\": 0.01", "\"point\": 2", "point must be at most 1")]
    public static void KnocksJson_NumberOutOfRange_NamesIt(string find, string replace, string problem) =>
        Assert.Contains(problem, DataFile.ProblemOf<KnockTunables>("knocks.json", new DataFile.Edit(find, replace)));
}

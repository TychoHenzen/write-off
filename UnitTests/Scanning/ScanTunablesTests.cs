using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class ScanTunablesTests
{
    [Fact]
    public static void ScanningJson_Loads_ClosePassReachesLessThanTheLongRange()
    {
        var scanner = DataFile.Load<ScanTunables>("scanning.json");

        Assert.True(scanner.ClosePass.Reach < scanner.LongRange.Reach);
    }

    [Theory]
    [InlineData("\"drift\": 0.6", "\"drift\": 1", "drift must be from 0 up to but not including 1")]
    [InlineData("\"drift\": 0.6", "\"drift\": -0.1", "drift must be from 0 up to but not including 1")]
    [InlineData("\"reach\": 3000", "\"reach\": 0", "long_range.reach must be above 0")]
    [InlineData("\"cone\": 0.35", "\"cone\": 0", "long_range.cone must be above 0")]
    [InlineData("\"share\": 0.14", "\"share\": 0", "long_range.mass.share must be above 0")]
    [InlineData(
        "\"least\": 2, \"step\": 1 },\n    \"width\"",
        "\"least\": 0, \"step\": 1 },\n    \"width\"",
        "long_range.length.least")]
    [InlineData("\"least\": 5, \"step\": 1", "\"least\": 5, \"step\": 0", "long_range.age.step must be above 0")]
    [InlineData("\"share\": 0.3", "\"share\": -1", "long_range.power.share must be above 0")]
    [InlineData("\"share\": 0.15, \"least\": 1,", "\"share\": 0, \"least\": 1,", "long_range.width.share")]
    [InlineData("\"cell\": 1", "\"cell\": 0", "long_range.outline.cell must be above 0")]
    [InlineData("\"blur\": 2", "\"blur\": -1", "long_range.outline.blur must be above 0")]
    [InlineData("\"reach\": 60", "\"reach\": 0", "close_pass.reach must be above 0")]
    [InlineData("\"share\": 0.15, \"least\": 2", "\"share\": 0, \"least\": 2", "close_pass.material.share")]
    [InlineData("\"rooms\": { \"share\": 0.25", "\"rooms\": { \"share\": 0", "close_pass.rooms.share")]
    [InlineData("\"hazards\": { \"share\": 0.25", "\"hazards\": { \"share\": 0", "close_pass.hazards.share")]
    [InlineData("\"name\": \"fuel\"", "\"name\": \"\"", "hazards[0] needs a look and a name")]
    [InlineData("\"look\": \"reactor-core\"", "\"look\": \"\"", "hazards[1] needs a look and a name")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<ScanTunables>("scanning.json", new(find, replace)),
            StringComparison.Ordinal);
}

using WriteOff.Core.Bay;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

public sealed class ShuttleTunablesTests
{
    private static readonly ShuttleTunables Shuttle = DataFile.Load<ShuttleTunables>("shuttle.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    [Fact]
    public static void ShuttleJson_Loads_TheSpawnIsWithinBoardingReach() =>
        Assert.True(System.Numerics.Vector3.Distance(Bay.PlayerSpawn, Shuttle.Pad) <= Shuttle.BoardReach);

    [Fact]
    public static void ShuttleJson_Loads_PadIsDugOut() => Assert.True(CraterRock.DugOut(Shuttle.Pad));

    [Fact]
    public static void ShuttleJson_Loads_FliesFasterThanTheSuit() =>
        Assert.True(Shuttle.Flight.TopSpeed > DataFile.Load<WriteOff.Core.Eva.EvaTunables>("eva.json").TopSpeed);

    [Theory]
    [InlineData("\"board_reach\": 12", "\"board_reach\": 0", "board_reach must be above 0")]
    [InlineData("\"approach_reach\": 200", "\"approach_reach\": 0", "approach_reach must be above 0")]
    [InlineData("\"approach_speed\": 50", "\"approach_speed\": -1", "approach_speed must be above 0")]
    [InlineData("\"standoff\": 42", "\"standoff\": 0", "standoff must be above 0")]
    [InlineData("\"top_speed\": 40.0", "\"top_speed\": 0", "top_speed must be above 0")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<ShuttleTunables>("shuttle.json", new(find, replace)),
            StringComparison.Ordinal);
}

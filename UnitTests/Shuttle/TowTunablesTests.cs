using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

public sealed class TowTunablesTests
{
    [Fact]
    public static void TowingJson_Loads_TheBeamHoldsAWreckInsideItsReach() =>
        Assert.True(Towed.Towing.HoldDistance < Towed.Towing.LockReach);

    [Theory]
    [InlineData("\"damping\": 20000", "\"damping\": 0", "damping must be above 0")]
    [InlineData("\"cool_rate\": 0.1", "\"cool_rate\": 0", "cool_rate must be above 0")]
    [InlineData("\"hold_distance\": 90", "\"hold_distance\": 0", "hold_distance must be above 0")]
    [InlineData("\"lock_reach\": 400", "\"lock_reach\": -1", "lock_reach must be above 0")]
    [InlineData("\"crush_speed\": 2", "\"crush_speed\": 0", "crush_speed must be above 0")]
    [InlineData("\"crush_reach\": 0.5", "\"crush_reach\": 0", "crush_reach must be above 0")]
    [InlineData("\"crushed_worth\": 0.2", "\"crushed_worth\": 1.5", "crushed_worth must be from 0 to 1")]
    [InlineData("\"crushed_worth\": 0.2", "\"crushed_worth\": -0.1", "crushed_worth must be from 0 to 1")]
    [InlineData("\"crushed_thickness\": 0.3", "\"crushed_thickness\": 0", "crushed_thickness must be above 0")]
    [InlineData("\"crushed_thickness\": 0.3", "\"crushed_thickness\": 2", "crushed_thickness must be above 0")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<TowTunables>("towing.json", new(find, replace)),
            StringComparison.Ordinal);
}

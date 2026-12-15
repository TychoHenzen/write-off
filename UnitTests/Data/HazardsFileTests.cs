using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped hazards file loads, and each of its numbers has to be above zero.</summary>
public sealed class HazardsFileTests
{
    [Fact]
    public static void HazardsJson_Loads_EveryNumberAboveZero()
    {
        var hazards = DataFile.Load<HazardTunables>("hazards.json");

        Assert.All(
            new[] { hazards.BlastSpeed, hazards.BlastReach, hazards.JetSeconds, hazards.FireSeconds },
            number => Assert.True(number > 0));
    }

    [Theory]
    [InlineData("\"blast_speed\": 3", "\"blast_speed\": 0", "blast_speed")]
    [InlineData("\"blast_reach\": 3", "\"blast_reach\": 0", "blast_reach")]
    [InlineData("\"jet_seconds\": 2", "\"jet_seconds\": 0", "jet_seconds")]
    [InlineData("\"fire_seconds\": 3", "\"fire_seconds\": -1", "fire_seconds")]
    public static void HazardsJson_NumberNotAboveZero_NamesIt(string find, string replace, string name) =>
        Assert.Contains(
            $"{name} must be above 0",
            DataFile.ProblemOf<HazardTunables>("hazards.json", new DataFile.Edit(find, replace)));
}

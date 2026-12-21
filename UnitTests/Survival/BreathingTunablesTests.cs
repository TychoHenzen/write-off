using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>The breathing a player hears: its rested pace, how it slows, and the file that sets both.</summary>
public sealed class BreathingTunablesTests
{
    [Fact]
    [Trait("Example", "E12")]
    public static void BreathSeconds_ViewSoftening_SlowsFromTheRestedBreathToTheSlowOne()
    {
        var breathing = DataFile.Load<BreathingTunables>("breathing.json");

        var breaths = new[] { breathing.BreathSeconds(0), breathing.BreathSeconds(0.5), breathing.BreathSeconds(1) };

        Assert.Equal(breathing.RestedBreathSeconds, breaths[0]);
        Assert.InRange(breaths[1], breaths[0] + 0.1, breaths[2] - 0.1);
        Assert.Equal(breathing.SlowBreathSeconds, breaths[2]);
    }

    [Theory]
    [InlineData("\"rested_breath_seconds\": 4", "\"rested_breath_seconds\": 0", "must be above 0")]
    [InlineData("\"slow_breath_seconds\": 6", "\"slow_breath_seconds\": 4", "must be above rested_breath_seconds")]
    [InlineData("\"breath_variation\": 0.1", "\"breath_variation\": 0", "must be above 0")]
    public static void Parse_BreathThatCannotSlow_FailsNamingIt(string find, string replace, string expected)
    {
        var problem = DataFile.ProblemOf<BreathingTunables>("breathing.json", new DataFile.Edit(find, replace));

        Assert.Contains(expected, problem, StringComparison.Ordinal);
    }
}

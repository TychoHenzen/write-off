using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessTunablesTests
{
    [Fact]
    public static void Parse_ShippedFile_PutsHeavyTirednessBetweenMildAndSevere()
    {
        var tunables = DataFile.Load<TirednessTunables>("tiredness.json");

        Assert.InRange(tunables.HeavyAfterSeconds, tunables.MildAfterSeconds, tunables.SevereAfterSeconds);
    }

    [Theory]
    [InlineData("\"heavy_after_seconds\": 2375", "\"heavy_after_seconds\": 1750")]
    [InlineData("\"heavy_after_seconds\": 2375", "\"heavy_after_seconds\": 4000")]
    public static void Parse_HeavyOutsideMildAndSevere_FailsNamingTheOrder(string find, string replace)
    {
        var problem = DataFile.ProblemOf<TirednessTunables>("tiredness.json", new DataFile.Edit(find, replace));

        Assert.Contains("must rise in that order", problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("\"heavy_drift_radians\": 0.15", "\"heavy_drift_radians\": 0", "heavy_drift_radians")]
    [InlineData("\"view_ease_seconds\": 0.8", "\"view_ease_seconds\": 0", "view_ease_seconds")]
    [InlineData("\"breath_seconds\": 6", "\"breath_seconds\": -1", "breath_seconds")]
    [InlineData("\"hard_work_extra\": 1", "\"hard_work_extra\": 0", "hard_work_extra")]
    public static void Parse_ViewDriftOrWorkValueNotAboveZero_FailsNamingIt(string find, string replace, string name)
    {
        var problem = DataFile.ProblemOf<TirednessTunables>("tiredness.json", new DataFile.Edit(find, replace));

        Assert.Contains($"{name} must be above 0", problem, StringComparison.Ordinal);
    }
}

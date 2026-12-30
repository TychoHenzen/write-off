using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
using static WriteOff.UnitTests.Support.Rescues;

namespace WriteOff.UnitTests.Survival;

public sealed class DistressCallShortageTests
{
    [Fact]
    [Trait("Example", "E4")]
    public static void Rescue_ThirstTakesHealthToZero_WakesWithWaterAndFiftyHealth()
    {
        var survival = DataFile.Load<SurvivalTunables>("survival.json");
        var supplied = OutOfAir(20);
        var today = supplied with { Stored = supplied.Stored with { Health = 20, WaterLitres = 0 } };
        var night = new Upkeep(survival).EndDay(today);

        var morning = Call.Rescue(night);

        Assert.Equal(0, night.Stored.Health);
        Assert.Equal(2 * survival.DailyWaterLitres, morning.Stored.WaterLitres);
        Assert.Equal(Health.RescueHealth, morning.Stored.Health);
    }
}

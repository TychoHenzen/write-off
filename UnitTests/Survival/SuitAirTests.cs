using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SuitAirTests
{
    private static readonly DistressTunables Tunables = DataFile.Load<DistressTunables>("distress.json");

    [Fact]
    [Trait("Example", "E15")]
    public static void Readout_FullSuit_ShowsThreeHoursLeft()
    {
        var air = new SuitAir(Tunables);

        var line = air.Readout;

        Assert.Equal("Suit air 3 h 0 min left", line);
    }
}

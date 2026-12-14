using System.Numerics;
using WriteOff.Core.Ring;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ring;

/// <summary>The wrecks of the shipped ring start out tumbling, and the shipped beam can stop them.</summary>
public sealed class WreckSpinTests
{
    // More shots than a player should need, so a wreck the beam cannot stop ends the count instead of hanging the run.
    private const int MostShots = 10;

    private static readonly RingLayout Ring = DataFile.Load<RingLayout>("ring.json");

    [Fact]
    [Trait("Example", "E8")]
    public static void RingJson_Loads_EveryWreckStartsTumblingFasterThanOnePulseStops() =>
        Assert.All(Ring.Wrecks, wreck => Assert.True(wreck.Spin.Length() > Towed.Towing.PulseDespin));

    [Fact]
    [Trait("Example", "E8")]
    public static void Fire_EveryShippedWreck_StopsInAFewShots() =>
        Assert.All(Ring.Wrecks, wreck => Assert.InRange(ShotsToStop(wreck.Spin), 2, 4));

    private static int ShotsToStop(Vector3 spin)
    {
        var beam = new TowBeam(Towed.Towing);
        var shots = 0;
        while (spin != Vector3.Zero && shots < MostShots)
        {
            spin = beam.Fire(TowState.Locked, spin).Spin;
            shots++;
        }

        return shots;
    }
}

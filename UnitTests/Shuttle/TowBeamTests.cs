using System.Numerics;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The shuttle's tow beam, with the numbers in <c>Data/towing.json</c>.</summary>
public sealed class TowBeamTests
{
    // More pulses than any test needs, so a pulse that never stops a spin ends the count instead of hanging the run.
    private const int MostPulses = 10;

    private static readonly TowTunables Towing = DataFile.Load<TowTunables>("towing.json");
    private static readonly TowBeam Beam = new(Towing);

    [Fact]
    [Trait("Example", "E8")]
    public static void Pulse_WreckTumblingAtTwoAndAHalfPulsesWorth_StopsOnTheThirdPulse()
    {
        var spin = new Vector3(0.6f, 0, 0.8f) * (2.5f * Towing.PulseDespin);

        var pulses = PulsesToStop(spin);

        Assert.Equal(3, pulses);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Pull_StretchedTenTimesPastWhereTheSpringReachesTheMaximum_PullsAtTheMaximumAlongTheStretch()
    {
        var stretch = new Vector3(0, 0.6f, -0.8f) * (10 * Towing.MaxPull / Towing.Stiffness);

        var pull = Beam.Pull(stretch);

        AssertVector.Near(new Vector3(0, 0.6f, -0.8f), pull / Towing.MaxPull);
    }

    // The heat gauge reads 0 when the beam is cold and 1 when it is full.
    [Fact]
    [Trait("Example", "E8")]
    public static void Heated_QuarterFullAndTowingForHalfAGaugesWorth_ClimbsToThreeQuarters()
    {
        var seconds = 0.5f / Towing.HeatRate;

        var heat = Beam.Heated(0.25f, seconds);

        Assert.Equal(0.75, heat, 1e-5);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Cooled_HalfFullAndHoldingNothingForAQuarterOfAGaugesWorth_FallsToAQuarter()
    {
        var seconds = 0.25f / Towing.CoolRate;

        var heat = Beam.Cooled(0.5f, seconds);

        Assert.Equal(0.25, heat, 1e-5);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Cooled_HoldingNothingForTenGaugesWorth_StopsAtEmpty() =>
        Assert.Equal(0, Beam.Cooled(0.3f, 10 / Towing.CoolRate));

    private static int PulsesToStop(Vector3 spin)
    {
        var pulses = 0;
        while (spin != Vector3.Zero && pulses < MostPulses)
        {
            spin = Beam.Pulse(spin);
            pulses++;
        }

        return pulses;
    }
}

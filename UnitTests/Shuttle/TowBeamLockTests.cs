using WriteOff.Core.Readouts;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The beam's lock and release controls.</summary>
public sealed class TowBeamLockTests
{
    private static readonly TowTunables Towing = Towed.Towing;
    private static readonly TowBeam Beam = new(Towing);

    [Fact]
    [Trait("Example", "E8")]
    public static void Lock_WreckWithinReach_Locks()
    {
        var step = Beam.Lock(TowState.Free, Towing.LockReach);

        Assert.Equal(TowState.Locked, step.State);
        Assert.Equal("Beam locked on the wreck ahead", step.Notice);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Lock_WreckOutOfReach_StaysFreeAndSaysHowFarItIs()
    {
        var away = Towing.LockReach + 100;

        var step = Beam.Lock(TowState.Free, away);

        Assert.Equal(TowState.Free, step.State);
        Assert.Equal(
            Wording.Invariant($"The wreck is {away:0} m away. Lock from within {Towing.LockReach:0} m"),
            step.Notice);
    }

    [Fact]
    public static void Lock_AlreadyLocked_StaysLocked() =>
        Assert.Equal(TowState.Locked, Beam.Lock(TowState.Locked, 10).State);

    [Fact]
    public static void Release_Locked_LetsTheWreckGo()
    {
        var step = TowBeam.Release(TowState.Locked);

        Assert.Equal(TowState.Free, step.State);
        Assert.Equal("Beam released", step.Notice);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Release_InTheCaptureZone_TheJawsTakeTheWreck()
    {
        const bool inCaptureZone = true;

        var step = TowBeam.Release(TowState.Locked, inCaptureZone);

        Assert.Equal(TowState.Free, step.State);
        Assert.True(step.Docked);
        Assert.Equal("The jaws hold the wreck", step.Notice);
    }

    [Fact]
    public static void Release_Free_SaysTheBeamIsNotLocked()
    {
        var step = TowBeam.Release(TowState.Free);

        Assert.Equal(TowState.Free, step.State);
        Assert.Equal("The beam is not locked", step.Notice);
    }
}

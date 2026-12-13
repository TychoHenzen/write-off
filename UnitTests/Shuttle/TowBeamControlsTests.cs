using System.Numerics;
using WriteOff.Core.Readouts;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The beam's controls: lock, fire and release, and what the beam does while it holds a wreck.</summary>
public sealed class TowBeamControlsTests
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
    public static void Release_Free_SaysTheBeamIsNotLocked()
    {
        var step = TowBeam.Release(TowState.Free);

        Assert.Equal(TowState.Free, step.State);
        Assert.Equal("The beam is not locked", step.Notice);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Fire_Locked_TakesOnePulseOffTheSpin()
    {
        var spin = new Vector3(0, 1, 0);

        var shot = Beam.Fire(TowState.Locked, spin);

        AssertVector.Near(Beam.Pulse(spin), shot.Spin);
        var left = 1 - Towing.PulseDespin;
        Assert.Equal(Wording.Invariant($"Pulse fired. The wreck spins at {left:0.00} rad/s"), shot.Notice);
    }

    [Fact]
    public static void Fire_Free_LeavesTheSpinAndAsksForALock()
    {
        var spin = new Vector3(0, 1, 0);

        var shot = Beam.Fire(TowState.Free, spin);

        Assert.Equal(spin, shot.Spin);
        Assert.Equal("Lock the beam on a wreck before you fire", shot.Notice);
    }

    [Fact]
    public static void Fire_WreckNotSpinning_SaysSo()
    {
        var shot = Beam.Fire(TowState.Locked, Vector3.Zero);

        Assert.Equal(Vector3.Zero, shot.Spin);
        Assert.Equal("The wreck is not spinning", shot.Notice);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Pull_WreckMovingAwayFromTheHold_PullsHarderThanAtRest()
    {
        var stretch = new Vector3(0, 0, -1);

        var atRest = Beam.Pull(stretch);
        var leaving = Beam.Pull(stretch, new Vector3(0, 0, 1));

        Assert.Equal(Towing.Stiffness, atRest.Length(), 1);
        Assert.Equal(Towing.Stiffness + Towing.Damping, leaving.Length(), 1);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Pull_WreckRacingTowardTheHold_BrakesIt()
    {
        var pull = Beam.Pull(new Vector3(0, 0, -1), new Vector3(0, 0, -1));

        Assert.True(pull.Z > 0, $"The beam pulled with {pull.Z} N along the wreck's way.");
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Pull_WreckRushingTheHold_NeverPullsPastTheMaximum()
    {
        var pull = Beam.Pull(new Vector3(0, 0, 1000), new Vector3(0, 0, 1000));

        Assert.True(pull.Length() <= Towing.MaxPull * 1.0001f, $"The beam pulled with {pull.Length()} N.");
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Heated_AlreadyNearlyFull_StopsAtAFullGauge() => Assert.Equal(1, Beam.Heated(0.99f, 1000), 5);

    [Fact]
    [Trait("Example", "E8")]
    public static void Heated_FewSecondsOfTowing_MovesTheGaugeClearly()
    {
        var heat = Beam.Heated(0, 3);

        Assert.InRange(heat, 0.1, 0.5);
    }
}

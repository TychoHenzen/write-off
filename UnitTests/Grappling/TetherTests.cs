using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>
/// A 60 kg piece on a 4 m tether, the hand at the origin aiming down -Z. The test grapple asks for 1 m/s^2 per metre
/// the hook is off its spot, less 1 m/s^2 per m/s it closes on the hand, and pulls up to 400 N.
/// </summary>
public sealed class TetherTests
{
    private static readonly GrappleTunables Tunables = ToolNumbers.Grapple;

    private static readonly Tether Held = new()
    {
        Part = new PartId("light"),
        Anchor = Vector3.Zero,
        Length = 4,
        Mass = 60,
    };

    private static readonly TetherEnds OnItsSpot = new()
    {
        Hand = Vector3.Zero,
        Aim = -Vector3.UnitZ,
        HandVelocity = Vector3.Zero,
        Hook = new Vector3(0, 0, -4),
        HookVelocity = Vector3.Zero,
    };

    [Fact]
    public static void Pull_HookStillOnItsSpot_NoForce() =>
        AssertVector.Near(Vector3.Zero, Held.Pull(OnItsSpot, Tunables));

    [Theory]
    [InlineData(-3, -60)]
    [InlineData(-5, 60)]
    public static void Pull_HookOffItsLength_SpringsItBackAlongTheAim(float hookZ, float forceZ) =>
        AssertVector.Near(new Vector3(0, 0, forceZ), Held.Pull(OnItsSpot with { Hook = new(0, 0, hookZ) }, Tunables));

    [Fact]
    public static void Pull_AimSwungAside_DrawsTheHookAcross() =>
        AssertVector.Near(new Vector3(240, 0, 240), Held.Pull(OnItsSpot with { Aim = Vector3.UnitX }, Tunables));

    [Fact]
    public static void Pull_HookClosingOnTheHand_DampsTheClosing() =>
        AssertVector.Near(
            new Vector3(0, 0, -120),
            Held.Pull(OnItsSpot with { HookVelocity = new(0, 0, 2) }, Tunables));

    [Fact]
    public static void Pull_HandKeepingPaceWithTheHook_NoDamping()
    {
        var together = OnItsSpot with { HandVelocity = new(0, 0, 2), HookVelocity = new(0, 0, 2) };

        AssertVector.Near(Vector3.Zero, Held.Pull(together, Tunables));
    }

    [Fact]
    public static void Pull_HeavyPieceFarOff_CappedAtTheMaxPull() =>
        AssertVector.Near(
            new Vector3(0, 0, -400),
            (Held with { Mass = 400 }).Pull(OnItsSpot with { Hook = new(0, 0, 1) }, Tunables));

    [Fact]
    public static void Pull_AnyEnds_NeverPastTheMaxPull() =>
        Prop.ForAll<sbyte, sbyte, sbyte>((x, y, z) =>
            {
                var ends = OnItsSpot with { Hook = new(x, y, z), HookVelocity = new(z, x, y) };
                return (Held with { Mass = 500 }).Pull(ends, Tunables).Length() <= Tunables.MaxPull + 1e-3f;
            })
            .QuickCheckThrowOnFailure();
}

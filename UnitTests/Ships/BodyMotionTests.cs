using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class BodyMotionTests
{
    [Fact]
    public static void CarriedTo_StillBody_PieceStaysStill() =>
        Assert.Equal(default, default(BodyMotion).CarriedTo(Vector3.Zero, new(3, 1, 2)));

    [Fact]
    public static void CarriedTo_DriftWithoutSpin_SameDrift()
    {
        var drift = new BodyMotion(new(1, 2, 3), Vector3.Zero);

        Assert.Equal(drift, drift.CarriedTo(Vector3.Zero, new(5, 0, 0)));
    }

    [Fact]
    public static void CarriedTo_SpinAboutZ_PieceOnXMovesAlongY()
    {
        var spin = new BodyMotion(Vector3.Zero, new(0, 0, 1));

        var piece = spin.CarriedTo(new(1, 0, 0), new(3, 0, 0));

        AssertVector.Near(new(0, 2, 0), piece.Linear);
        AssertVector.Near(spin.Angular, piece.Angular);
    }

    [Fact]
    public static void CarriedTo_ThereAndBack_SameMotion() =>
        Prop.ForAll(Gen.Choose(-64, 64).Select(value => value / 16f).ArrayOf(12).ToArbitrary(), v =>
        {
            var motion = new BodyMotion(new(v[0], v[1], v[2]), new(v[3], v[4], v[5]));
            var (from, to) = (new Vector3(v[6], v[7], v[8]), new Vector3(v[9], v[10], v[11]));
            var back = motion.CarriedTo(from, to).CarriedTo(to, from);
            return Vector3.Distance(motion.Linear, back.Linear) < 1e-3f && motion.Angular == back.Angular;
        }).QuickCheckThrowOnFailure();
}

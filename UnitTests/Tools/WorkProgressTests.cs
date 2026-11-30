using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class WorkProgressTests
{
    private static readonly SeverJob Bolt = new(new JointId(1), 2, 0);

    [Fact]
    public static void Advance_FromNothing_StartsAtTheDelta() =>
        Assert.Equal(new WorkProgress(Bolt, 0.5f), WorkProgress.Advance(null, Bolt, 0.5f));

    [Fact]
    public static void Advance_SameJob_AddsUp() =>
        Assert.Equal(1.5f, WorkProgress.Advance(new WorkProgress(Bolt, 1), Bolt, 0.5f).Seconds);

    [Fact]
    public static void Advance_OtherJoint_StartsOver() =>
        Assert.Equal(0.5f, WorkProgress.Advance(new WorkProgress(Bolt, 1), Bolt with { Joint = new(2) }, 0.5f).Seconds);

    [Fact]
    public static void Advance_SameJointOtherTool_StartsOver() =>
        Assert.Equal(0.5f, WorkProgress.Advance(new WorkProgress(Bolt, 1), Bolt with { Slag = 4 }, 0.5f).Seconds);

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(1, 0.5f, false)]
    [InlineData(2, 1, true)]
    [InlineData(3, 1, true)]
    public static void Fraction_HeldSeconds_ClampedShareOfTheJob(float held, float fraction, bool done)
    {
        var progress = new WorkProgress(Bolt, held);

        Assert.Equal(fraction, progress.Fraction);
        Assert.Equal(done, progress.Done);
    }
}

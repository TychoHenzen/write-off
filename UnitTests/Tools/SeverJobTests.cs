using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class SeverJobTests
{
    private static readonly ToolTunables Set = ToolNumbers.Set;

    private static readonly ToolSelection Driver = ToolSelection.Start;

    private static readonly ToolSelection Precision = new(ToolKind.Cutter, CutterMode.Precision);

    private static readonly ToolSelection Lance = new(ToolKind.Cutter, CutterMode.Lance);

    [Fact]
    public static void For_DriverOnAWeld_None() => Assert.Null(SeverJob.For(Driver, Joint(JointKind.Weld), Set));

    [Fact]
    public static void For_DriverOnABolt_DriverTimeAndNoSlag() =>
        Assert.Equal(
            new SeverJob(new JointId(5), 1.5f, 0, Set.Surge),
            SeverJob.For(Driver, Joint(JointKind.Bolt), Set));

    [Fact]
    public static void For_PrecisionOnAWeld_PrecisionTimeAndNoSlag() =>
        Assert.Equal(
            new SeverJob(new JointId(5), 6, 0, Set.Surge),
            SeverJob.For(Precision, Joint(JointKind.Weld), Set));

    [Fact]
    public static void For_LanceOnAClip_LanceTimeAndSlag() =>
        Assert.Equal(
            new SeverJob(new JointId(5), 1, 4, Set.Surge),
            SeverJob.For(Lance, Joint(JointKind.Clip), Set));

    [Fact]
    public static void For_GrappleOnABolt_None() =>
        Assert.Null(SeverJob.For(Driver with { Tool = ToolKind.Grapple }, Joint(JointKind.Bolt), Set));

    private static Joint Joint(JointKind kind) => new Joint
    {
        Id = new JointId(5),
        Kind = kind,
        A = new PartId("a"),
        B = new PartId("b"),
        Position = Vector3.Zero,
    };
}

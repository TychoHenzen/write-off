using System.Numerics;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

/// <summary>The shipped scanner reaches 3,000 m and picks wrecks within 0.35 rad of the line of sight.</summary>
public sealed class ScanTargetTests
{
    private static readonly ScanTarget Target = new(Scanned.Scanner.LongRange);

    private static readonly Sight AlongZ = new(Vector3.Zero, -Vector3.UnitZ);

    [Fact]
    public static void Aim_OnThePad_PicksNoneAndSaysToLaunch()
    {
        var aim = Target.Aim(ShuttleState.Boarded, AlongZ, [new(0, 0, -100)]);

        Assert.Equal(new ScanAim(null, "Launch the shuttle into the ring to scan wrecks"), aim);
    }

    [Fact]
    public static void Aim_TwoWrecksInTheCone_PicksTheOneNearestTheLineOfSight()
    {
        var aim = Target.Aim(ShuttleState.Flying, AlongZ, [new(20, 0, -100), new(5, 0, -500)]);

        Assert.Equal(new ScanAim(1, ""), aim);
    }

    [Fact]
    public static void Aim_WreckOutsideTheCone_PicksNoneAndSaysToTurn()
    {
        var aim = Target.Aim(ShuttleState.Flying, AlongZ, [new(100, 0, -100)]);

        Assert.Equal(new ScanAim(null, "No wreck in the scanner's sight. Turn toward one"), aim);
    }

    [Fact]
    public static void Aim_WreckBeyondReach_PicksNone() =>
        Assert.Null(Target.Aim(ShuttleState.Flying, AlongZ, [new(0, 0, -3500)]).Wreck);

    [Fact]
    public static void Aim_WreckWhereTheScannerIs_PicksIt() =>
        Assert.Equal(0, Target.Aim(ShuttleState.Flying, AlongZ, [Vector3.Zero]).Wreck);
}

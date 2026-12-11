using System.Numerics;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The shipped shuttle passes 42 m from a wreck's middle and flies in at 50 m/s.</summary>
public sealed class ClosePassFlightTests
{
    private static readonly ClosePassFlight Flight = new(DataFile.Load<ShuttleTunables>("shuttle.json"));

    [Fact]
    public static void PassPoint_ShuttleOutAlongX_StandsOffOnTheShuttlesSide() =>
        AssertVector.Near(new Vector3(52, 0, 0), Flight.PassPoint(new Vector3(300, 0, 0), new Vector3(10, 0, 0)));

    [Fact]
    public static void PassPoint_ShuttleAtTheWrecksMiddle_StandsOffAlongZ() =>
        AssertVector.Near(new Vector3(0, 0, 42), Flight.PassPoint(Vector3.Zero, Vector3.Zero));

    [Fact]
    public static void Step_FarFromThePassPoint_FliesAtTheApproachSpeed() =>
        AssertVector.Near(new Vector3(0, 0, 95), Flight.Step(new Vector3(0, 0, 100), Vector3.Zero, 0.1f));

    [Fact]
    public static void Step_NearerThanOneTick_StopsOnThePassPoint() =>
        Assert.Equal(Vector3.Zero, Flight.Step(new Vector3(0, 0, 2), Vector3.Zero, 0.1f));
}

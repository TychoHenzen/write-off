using System.Numerics;
using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>
/// The shipped shuttle flies itself in from within 200 m of a wreck's middle, at 50 m/s, to pass 42 m from it.
/// </summary>
public sealed class ClosePassFlightTests
{
    private static readonly ClosePassFlight Flight = new(DataFile.Load<ShuttleTunables>("shuttle.json"));

    [Fact]
    public static void Approach_ShuttleOutAlongX_StandsOffOnTheShuttlesSide() => AssertVector.Near(
        new Vector3(52, 0, 0),
        Flight.Approach(new Vector3(200, 0, 0), new Vector3(10, 0, 0)).PassPoint!.Value);

    [Fact]
    public static void Approach_ShuttleAtTheWrecksMiddle_StandsOffAlongZ() =>
        AssertVector.Near(new Vector3(0, 0, 42), Flight.Approach(Vector3.Zero, Vector3.Zero).PassPoint!.Value);

    [Fact]
    public static void Approach_WithinReach_SaysItFliesIn() =>
        Assert.Equal("Flying in to pass the wreck", Flight.Approach(new Vector3(0, 0, 200), Vector3.Zero).Notice);

    [Fact]
    public static void Approach_FartherThanTheReach_StaysAndSaysHowNearToFly() =>
        Assert.Equal(
            new PassApproach(null, "Fly within 200 m of the wreck to make a close pass"),
            Flight.Approach(new Vector3(0, 300, -2600), Vector3.Zero));

    [Fact]
    public static void Step_FarFromThePassPoint_FliesAtTheApproachSpeed() =>
        AssertVector.Near(new Vector3(0, 0, 95), Flight.Step(new Vector3(0, 0, 100), Vector3.Zero, 0.1f));

    [Fact]
    public static void Step_NearerThanOneTick_StopsOnThePassPoint() =>
        Assert.Equal(Vector3.Zero, Flight.Step(new Vector3(0, 0, 2), Vector3.Zero, 0.1f));
}

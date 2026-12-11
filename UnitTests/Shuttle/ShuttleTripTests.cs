using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The shipped shuttle can be boarded from within 12 m of its middle.</summary>
public sealed class ShuttleTripTests
{
    private static readonly ShuttleTunables Shuttle = DataFile.Load<ShuttleTunables>("shuttle.json");

    [Fact]
    public static void Board_ParkedWithinReach_Boards() =>
        Assert.Equal(new ShuttleStep(ShuttleState.Boarded, "Aboard the shuttle"), Board(ShuttleState.Parked, 9));

    [Fact]
    public static void Board_ParkedOutOfReach_StaysParkedAndSaysHowFar() =>
        Assert.Equal(
            new ShuttleStep(ShuttleState.Parked, "The shuttle is 30 m away. Board it from within 12 m"),
            Board(ShuttleState.Parked, 30));

    [Fact]
    public static void Board_Boarded_LeavesTheShuttle() =>
        Assert.Equal(new ShuttleStep(ShuttleState.Parked, "Left the shuttle"), Board(ShuttleState.Boarded, 0));

    [Fact]
    public static void Board_Flying_StaysAboard() =>
        Assert.Equal(ShuttleState.Flying, Board(ShuttleState.Flying, 0).State);

    [Fact]
    public static void Launch_Boarded_FliesIntoTheRing() =>
        Assert.Equal(
            new ShuttleStep(ShuttleState.Flying, "Launched into the middle band of the ring"),
            ShuttleTrip.Launch(ShuttleState.Boarded));

    [Fact]
    public static void Launch_Flying_FliesHome() =>
        Assert.Equal(ShuttleState.Boarded, ShuttleTrip.Launch(ShuttleState.Flying).State);

    [Fact]
    public static void Launch_Parked_StaysParked() =>
        Assert.Equal(
            new ShuttleStep(ShuttleState.Parked, "Board the shuttle before you launch it"),
            ShuttleTrip.Launch(ShuttleState.Parked));

    [Fact]
    public static void Where_Flying_InTheRing() =>
        Assert.Equal("Shuttle, in the middle band of the ring", ShuttleTrip.Where(ShuttleState.Flying));

    [Fact]
    public static void Where_Boarded_OnThePad() =>
        Assert.Equal("Shuttle, on its pad in the bay", ShuttleTrip.Where(ShuttleState.Boarded));

    private static ShuttleStep Board(ShuttleState state, float distance) => ShuttleTrip.Board(state, distance, Shuttle);
}

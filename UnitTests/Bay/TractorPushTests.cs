using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>The test beams push at 0.5 m/s^2, toward a centre at (0, -4, 0).</summary>
public sealed class TractorPushTests
{
    private static readonly TractorPush Push = new() { Pull = 0.5f };

    private static readonly Vector3 Centre = new(0, -4, 0);

    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceAboveTheCentreRising_PushesItBackDown()
    {
        var push = Push.PushOn(Centre, new Vector3(0, 6, 0), Vector3.UnitY);

        AssertVector.Near(-Vector3.UnitY, Vector3.Normalize(push));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceAtRestAboveTheCentre_PushesItDownTowardTheHull()
    {
        var push = Push.PushOn(Centre, new Vector3(0, 6, 0), Vector3.Zero);

        AssertVector.Near(-Vector3.UnitY, Vector3.Normalize(push));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceAtRestWithinTheRestRadius_None()
    {
        var push = (Push with { RestRadius = 5 }).PushOn(Centre, new Vector3(0, -1, 0), Vector3.Zero);

        Assert.Equal(Vector3.Zero, push);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void InReach_PieceCaughtByADropPointsField_LeftToTheField()
    {
        string[] awake = ["roof plate", "deck in the ferrous bin"];
        var caught = new HashSet<string> { "deck in the ferrous bin" };

        var pushed = TractorPush.InReach(awake, caught);

        Assert.Equal(["roof plate"], pushed);
    }

    // The hauler's keel runs along Z through the centre, so a piece freed near a bow or stern end rests far from the
    // centre but close to the keel.
    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceAtRestNearTheKeelLineFarAlongIt_None()
    {
        var push = (Push with { RestRadius = 10 }).PushOn(Centre, new Vector3(2, -4, 15), Vector3.Zero);

        Assert.Equal(Vector3.Zero, push);
    }

    // Like the deck plate left still 16 m above the light alloy bin, 22 to 25 m from the keel's line.
    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceAtRestBeyondTheReach_None()
    {
        var push = (Push with { RestRadius = 5, Reach = 18 }).PushOn(Centre, new Vector3(0, 20, 0), Vector3.Zero);

        Assert.Equal(Vector3.Zero, push);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceBeyondTheRestRadiusDriftingInSlowly_KeepsPushingItIn()
    {
        var push = (Push with { RestRadius = 5 }).PushOn(Centre, new Vector3(0, 6, 0), new Vector3(0, -0.1f, 0));

        AssertVector.Near(-Vector3.UnitY, Vector3.Normalize(push));
    }

    // The push never drives a piece faster than 1 m/s.
    [Fact]
    [Trait("Example", "E3")]
    public static void PushOn_PieceBeyondTheRestRadiusDriftingInAtOneMetrePerSecond_None()
    {
        var push = (Push with { RestRadius = 5 }).PushOn(Centre, new Vector3(0, 6, 0), -Vector3.UnitY);

        Assert.Equal(Vector3.Zero, push);
    }
}

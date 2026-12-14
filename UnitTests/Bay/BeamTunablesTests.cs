using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>
/// Beams that change a piece's velocity by at most 0.5 m/s^2 and carry it back at up to 1 m/s, round a work area
/// 10 m on each side centred on the origin.
/// </summary>
public sealed class BeamTunablesTests
{
    private const float Frame = 1f / 60;

    private static readonly BeamTunables Beams = new()
    {
        Pull = 0.5f,
        MaxSpeed = 1,
        RestMargin = 2,
        Draw = new DrawTunables { ReachSeconds = 1, PullSeconds = 3 },
        Emitters =
        [
            new EmitterArm { Head = new(-10, -10, 0), Foot = new(-12, -10, 0) },
            new EmitterArm { Head = new(10, 5, 0), Foot = new(12, 6, 0) },
        ],
    };

    private static readonly Box Area = new(Vector3.Zero, new(10, 10, 10));

    [Fact]
    public static void PushOn_InsideTheWorkArea_None() =>
        Assert.Equal(Vector3.Zero, Beams.PushOn(Area, new PieceMotion(new(4, 0, 0), new(0, 3, 0)), Frame));

    [Fact]
    public static void PushOn_OutsideAtRest_PullsStraightBackAtFullPull() =>
        AssertVector.Near(new(-0.5f, 0, 0), Beams.PushOn(Area, new PieceMotion(new(13, 0, 0), Vector3.Zero), Frame));

    // Half a metre out, the return speed is the square root of 0.5 times 0.5: 0.5 m/s.
    [Fact]
    public static void PushOn_ComingBackAtTheReturnSpeed_None() =>
        AssertVector.Near(Vector3.Zero, Beams.PushOn(Area, new PieceMotion(new(0, 5.5f, 0), new(0, -0.5f, 0)), Frame));

    // A change of 0.005 m/s is less than one frame's pull of 0.5 / 60 m/s, so the beams make it in that frame.
    [Fact]
    public static void PushOn_ShortOfTheReturnSpeedByLessThanOneFrame_MakesUpTheRestInThatFrame() =>
        AssertVector.Near(
            new(0, -0.3f, 0),
            Beams.PushOn(Area, new PieceMotion(new(0, 5.5f, 0), new(0, -0.495f, 0)), Frame));

    [Fact]
    public static void Problems_Valid_None() => Assert.Empty(Beams.Problems());

    [Fact]
    public static void Problems_NothingAboveZeroAndNoEmitters_NamesEach()
    {
        var flat = Beams with { Pull = 0, MaxSpeed = -1, RestMargin = 0, Emitters = [] };

        var names = flat.Problems().Select(problem => problem.Split(' ')[0]);

        Assert.Equal(["pull", "max_speed", "rest_margin", "emitters"], names);
    }

    [Fact]
    public static void Problems_ArmWithItsFootOnItsHead_NamesThatEmitter()
    {
        var stub = Beams with { Emitters = [Beams.Emitters[0], Beams.Emitters[1] with { Foot = new(10, 5, 0) }] };

        Assert.Equal(["emitters[1] has its foot on its head, so it has no arm"], stub.Problems());
    }

    [Fact]
    public static void Problems_DrawWithNoTimeToReach_NamesIt()
    {
        var slow = Beams with { Draw = Beams.Draw with { ReachSeconds = 0 } };

        Assert.Equal(["draw.reach_seconds must be above 0, was 0"], slow.Problems());
    }

    [Fact]
    public static void WorkArea_Wreck_GrownByTheMarginOnEverySide() =>
        Assert.Equal(new Box(new(1, 2, 3), new(8, 9, 10)), Beams.WorkArea(new Box(new(1, 2, 3), new(4, 5, 6))));

    [Fact]
    public static void HoldPoints_Clamp_ThePointOfTheClampNearestEachEmitter() =>
        Assert.Equal([new(-1, -1, 0), new(1, 1, 0)], Beams.HoldPoints(new Box(Vector3.Zero, new(2, 2, 10))));
}

using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaSuitTurnTests
{
    private static readonly EvaPose Still = Suit.Drifting(Vector3.Zero);

    [Fact]
    public static void Step_MouseRight_YawsForwardTowardPlusX() =>
        AssertVector.Near(
            new(MathF.Sin(0.1f), 0, -MathF.Cos(0.1f)),
            Suit.Forward(Suit.Step(Still, new() { Look = new(10, 0) }, 1)));

    [Fact]
    public static void Step_MouseDown_PitchesForwardDown() =>
        AssertVector.Near(
            new(0, -MathF.Sin(0.1f), -MathF.Cos(0.1f)),
            Suit.Forward(Suit.Step(Still, new() { Look = new(0, 10) }, 1)));

    [Fact]
    public static void Step_RollRight_TiltsUpTowardPlusXAtTheRollRate() =>
        AssertVector.Near(new(MathF.Sin(1), MathF.Cos(1), 0), Suit.Up(Suit.Step(Still, new() { Roll = 1 }, 0.5f)));

    [Fact]
    public static void Step_RollLeft_TiltsUpTowardMinusXAtTheRollRate() =>
        AssertVector.Near(new(-MathF.Sin(1), MathF.Cos(1), 0), Suit.Up(Suit.Step(Still, new() { Roll = -1 }, 0.5f)));

    [Fact]
    public static void Step_MouseRightAfterRollingRight_YawsAboutTheSuitUp()
    {
        var rolled = new EvaPose(Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -MathF.PI / 2), Vector3.Zero);

        var forward = Suit.Forward(Suit.Step(rolled, new() { Look = new(10, 0) }, 1));

        AssertVector.Near(new(0, -MathF.Sin(0.1f), -MathF.Cos(0.1f)), forward);
    }

    [Fact]
    public static void Step_AnyTurn_KeepsTheOrientationUnitLength() =>
        Prop.ForAll<short, short, sbyte>((lookX, lookY, roll) =>
            {
                var input = new EvaInput { Look = new(lookX, lookY), Roll = roll / 128f };
                return MathF.Abs(Suit.Step(Still, input, 0.1f).Orientation.Length() - 1) < 1e-5f;
            })
            .QuickCheckThrowOnFailure();
}

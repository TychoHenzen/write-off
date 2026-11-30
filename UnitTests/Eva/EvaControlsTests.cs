using System.Numerics;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaControlsTests
{
    public static TheoryData<string, Vector3> ThrustAxes { get; } = new()
    {
        { "thrust_forward", -Vector3.UnitZ },
        { "thrust_back", Vector3.UnitZ },
        { "thrust_left", -Vector3.UnitX },
        { "thrust_right", Vector3.UnitX },
        { "thrust_up", Vector3.UnitY },
        { "thrust_down", -Vector3.UnitY },
    };

    [Theory]
    [MemberData(nameof(ThrustAxes))]
    public static void Read_OneThrustHeld_ThrustsAlongItsAxis(string action, Vector3 expected) =>
        AssertVector.Near(expected, EvaControls.Read(Held(action), Vector2.Zero).Thrust);

    [Fact]
    public static void Read_OpposingThrustsHeld_Cancel() =>
        AssertVector.Near(Vector3.Zero, EvaControls.Read(Held("thrust_left", "thrust_right"), Vector2.Zero).Thrust);

    [Theory]
    [InlineData("roll_left", -1)]
    [InlineData("roll_right", 1)]
    public static void Read_RollHeld_RollsThatWay(string action, float expected) =>
        Assert.Equal(expected, EvaControls.Read(Held(action), Vector2.Zero).Roll);

    [Fact]
    public static void Read_BrakeHeld_Brakes() => Assert.True(EvaControls.Read(Held("brake"), Vector2.Zero).Brake);

    [Fact]
    public static void Read_NothingHeld_IsIdleWithTheMouseTravel() =>
        Assert.Equal(new EvaInput { Look = new(3, -4) }, EvaControls.Read(Held(), new(3, -4)));

    [Fact]
    public static void Read_AsksOnlyAboutListedActions()
    {
        var asked = new List<string>();

        EvaControls.Read(
            action =>
            {
                asked.Add(action);
                return 0;
            },
            Vector2.Zero);

        Assert.Equal(EvaControls.Actions.Order(), asked.Distinct().Order());
    }

    private static Func<string, float> Held(params string[] actions) => action => actions.Contains(action) ? 1 : 0;
}

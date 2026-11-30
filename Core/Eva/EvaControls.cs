using System.Numerics;

namespace WriteOff.Core.Eva;

/// <summary>The input actions EVA movement reads, and how their strengths become an <see cref="EvaInput"/>.</summary>
public static class EvaControls
{
    private const string ThrustForward = "thrust_forward";
    private const string ThrustBack = "thrust_back";
    private const string ThrustLeft = "thrust_left";
    private const string ThrustRight = "thrust_right";
    private const string ThrustUp = "thrust_up";
    private const string ThrustDown = "thrust_down";
    private const string RollLeft = "roll_left";
    private const string RollRight = "roll_right";
    private const string Brake = "brake";

    /// <summary>Every action <see cref="Read"/> asks about. The controls file must bind each one.</summary>
    public static IReadOnlyList<string> Actions { get; } =
        [ThrustForward, ThrustBack, ThrustLeft, ThrustRight, ThrustUp, ThrustDown, RollLeft, RollRight, Brake];

    /// <summary>Builds one tick's suit input.</summary>
    /// <param name="strength">How far an action is pressed, from 0 to 1.</param>
    /// <param name="look">Mouse travel since the last tick, in pixels.</param>
    public static EvaInput Read(Func<string, float> strength, Vector2 look) => new()
    {
        Thrust = new Vector3(
            Axis(strength, ThrustLeft, ThrustRight),
            Axis(strength, ThrustDown, ThrustUp),
            Axis(strength, ThrustForward, ThrustBack)),
        Roll = Axis(strength, RollLeft, RollRight),
        Look = look,
        Brake = strength(Brake) > 0,
    };

    private static float Axis(Func<string, float> strength, string negative, string positive) =>
        strength(positive) - strength(negative);
}

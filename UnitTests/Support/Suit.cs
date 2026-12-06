using System.Numerics;
using WriteOff.Core.Eva;

namespace WriteOff.UnitTests.Support;

/// <summary>A suit with round numbers, so expected motion is easy to work out by hand.</summary>
internal static class Suit
{
    public static readonly EvaTunables Tunables = new()
    {
        ThrustAcceleration = 4,
        TopSpeed = 6,
        BrakeDeceleration = 6,
        RollRate = 2,
        RollAcceleration = 4,
        RollBrakeDeceleration = 6,
        LookSensitivity = 0.01f,
    };

    public static EvaPose Drifting(Vector3 velocity) => new(Quaternion.Identity, velocity);

    public static EvaPose Step(EvaPose pose, EvaInput input, float deltaSeconds) =>
        new EvaSuit(Tunables).Step(pose, input, deltaSeconds);

    public static Vector3 Forward(EvaPose pose) => Vector3.Transform(-Vector3.UnitZ, pose.Orientation);

    public static Vector3 Up(EvaPose pose) => Vector3.Transform(Vector3.UnitY, pose.Orientation);
}

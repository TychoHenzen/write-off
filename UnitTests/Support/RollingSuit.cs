using System.Numerics;
using WriteOff.Core.Eva;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// A suit with the issue's roll: 1.5 rad/s at full rate, reached in 1.5 s of holding a roll key and stopped in 1 s of
/// brake. It steps in 60 Hz ticks, the way the game does.
/// </summary>
internal static class RollingSuit
{
    public const float Tick = 1f / 60;

    private static readonly EvaSuit Real =
        new(Suit.Tunables with { RollRate = 1.5f, RollAcceleration = 1, RollBrakeDeceleration = 1.5f });

    public static EvaPose Step(EvaPose pose, EvaInput input) => Real.Step(pose, input, Tick);

    public static EvaPose Hold(EvaPose pose, EvaInput input, float seconds)
    {
        for (var tick = 0; tick < MathF.Round(seconds / Tick); tick++)
        {
            pose = Step(pose, input);
        }

        return pose;
    }

    /// <summary>The angle the suit's up turned toward plus X between two poses, negative when it turned left.</summary>
    public static float RolledRight(EvaPose from, EvaPose to)
    {
        var up = Vector3.Transform(Vector3.UnitY, Quaternion.Inverse(from.Orientation) * to.Orientation);
        return MathF.Atan2(up.X, up.Y);
    }
}

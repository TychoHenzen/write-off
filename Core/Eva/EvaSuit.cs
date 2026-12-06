using System.Numerics;

namespace WriteOff.Core.Eva;

/// <summary>
/// Zero-g suit motion: thrusters push along the player's own axes, nothing slows the player's drift but the brake,
/// the roll keys build up a roll that carries on after they are let go until the brake slows it, and the mouse turns
/// the player about their own axes.
/// </summary>
public sealed class EvaSuit
{
    private readonly EvaTunables _tunables;

    public EvaSuit(EvaTunables tunables) => _tunables = tunables;

    /// <summary>Advances the pose by one tick of <paramref name="deltaSeconds"/>.</summary>
    public EvaPose Step(EvaPose pose, EvaInput input, float deltaSeconds)
    {
        var rollRate = input.Brake
            ? SlowRoll(pose.RollRate, deltaSeconds)
            : SpinUp(pose.RollRate, input.Roll, deltaSeconds);
        var orientation = Turn(pose.Orientation, input.Look, rollRate * deltaSeconds);
        var velocity = input.Brake
            ? Brake(pose.Velocity, deltaSeconds)
            : Thrust(pose.Velocity, Vector3.Transform(ClampLength(input.Thrust, 1), orientation), deltaSeconds);
        return new EvaPose(orientation, velocity) { RollRate = rollRate };
    }

    // ASSUMPTION: a part-pressed roll input builds the roll up more slowly toward the same full rate, as part thrust
    // does. The roll keys only give -1, 0 or 1.
    private float SpinUp(float rollRate, float input, float deltaSeconds)
    {
        var next = rollRate + (input * _tunables.RollAcceleration * deltaSeconds);
        return Math.Clamp(next, -_tunables.RollRate, _tunables.RollRate);
    }

    // ASSUMPTION: the brake slows the roll at the same rate number as it slows the drift, until a case needs the roll
    // to have a rate of its own.
    private float SlowRoll(float rollRate, float deltaSeconds)
    {
        var slower = MathF.Max(0, MathF.Abs(rollRate) - (_tunables.BrakeDeceleration * deltaSeconds));
        return MathF.CopySign(slower, rollRate);
    }

    private Quaternion Turn(Quaternion orientation, Vector2 look, float rollAngle)
    {
        var yaw = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -look.X * _tunables.LookSensitivity);
        var pitch = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -look.Y * _tunables.LookSensitivity);
        var roll = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -rollAngle);
        return Quaternion.Normalize(orientation * yaw * pitch * roll);
    }

    // ASSUMPTION: the suit computer only refuses thrust that would raise speed past the top speed. It never slows
    // the player itself, so a player thrown faster by a collision keeps that speed until they brake.
    private Vector3 Thrust(Vector3 velocity, Vector3 worldThrust, float deltaSeconds)
    {
        var next = velocity + (worldThrust * _tunables.ThrustAcceleration * deltaSeconds);
        return ClampLength(next, MathF.Max(velocity.Length(), _tunables.TopSpeed));
    }

    private Vector3 Brake(Vector3 velocity, float deltaSeconds)
    {
        var speed = velocity.Length();
        var slower = MathF.Max(0, speed - (_tunables.BrakeDeceleration * deltaSeconds));
        return speed > 0 ? velocity * (slower / speed) : Vector3.Zero;
    }

    private static Vector3 ClampLength(Vector3 value, float maxLength)
    {
        var length = value.Length();
        return length > maxLength ? value * (maxLength / length) : value;
    }
}

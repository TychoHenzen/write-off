using Godot;

namespace WriteOff.Game.Common;

/// <summary>Converts vectors and rotations between Godot and <c>System.Numerics</c>, where nodes call Core.</summary>
public static class Numerics
{
    public static System.Numerics.Vector2 ToNumerics(this Vector2 value) => new(value.X, value.Y);

    public static System.Numerics.Vector3 ToNumerics(this Vector3 value) => new(value.X, value.Y, value.Z);

    public static Vector3 ToGodot(this System.Numerics.Vector3 value) => new(value.X, value.Y, value.Z);

    public static System.Numerics.Quaternion ToNumerics(this Quaternion value) =>
        new(value.X, value.Y, value.Z, value.W);

    public static Quaternion ToGodot(this System.Numerics.Quaternion value) => new(value.X, value.Y, value.Z, value.W);
}

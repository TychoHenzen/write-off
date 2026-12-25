using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Common;

/// <summary>Converts vectors and rotations between Godot and <c>System.Numerics</c>, where nodes call Core.</summary>
public static class Numerics
{
    public static System.Numerics.Vector2 ToNumerics(this Vector2 value) => new(value.X, value.Y);

    public static System.Numerics.Vector3 ToNumerics(this Vector3 value) => new(value.X, value.Y, value.Z);

    public static Vector2 ToGodot(this System.Numerics.Vector2 value) => new(value.X, value.Y);

    public static Vector3 ToGodot(this System.Numerics.Vector3 value) => new(value.X, value.Y, value.Z);

    public static System.Numerics.Quaternion ToNumerics(this Quaternion value) =>
        new(value.X, value.Y, value.Z, value.W);

    public static Quaternion ToGodot(this System.Numerics.Quaternion value) => new(value.X, value.Y, value.Z, value.W);

    public static Box ToNumerics(this Aabb value) => new(value.GetCenter().ToNumerics(), value.Size.ToNumerics());

    /// <summary>An affine transform. <c>System.Numerics</c> keeps each axis in a row, and Godot in a column.</summary>
    public static Transform3D ToGodot(this System.Numerics.Matrix4x4 value) => new(
        new Basis(
            new Vector3(value.M11, value.M12, value.M13),
            new Vector3(value.M21, value.M22, value.M23),
            new Vector3(value.M31, value.M32, value.M33)),
        new Vector3(value.M41, value.M42, value.M43));
}

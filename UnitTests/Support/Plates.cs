using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Slices for tests, as planes across the X axis or at an angle about the Y axis.</summary>
internal static class Plates
{
    /// <summary>The slice through <paramref name="part"/> along x = <paramref name="x"/>, facing +X.</summary>
    public static PartSlice AtX(string part, float x) => new(new PartId(part), new Plane(Vector3.UnitX, -x));

    /// <summary>
    /// A slice through <see cref="ShipFiles.Chain"/>'s plate at the point (x, z) on its top, facing
    /// <paramref name="degrees"/> about the Y axis from +X.
    /// </summary>
    public static PartSlice Through(float x, float z, int degrees)
    {
        var angle = degrees * MathF.PI / 180;
        var normal = new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle));
        return new PartSlice(new PartId("plate"), new Plane(normal, -Vector3.Dot(normal, new Vector3(x, 0.6f, z))));
    }
}

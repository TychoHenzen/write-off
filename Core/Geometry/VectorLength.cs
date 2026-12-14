using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>Length limits on <see cref="Vector3"/>s.</summary>
internal static class VectorLength
{
    /// <summary><paramref name="value"/> in the same direction, no longer than <paramref name="maxLength"/>.</summary>
    public static Vector3 Clamp(Vector3 value, float maxLength)
    {
        var length = value.Length();
        return length > maxLength ? value * (maxLength / length) : value;
    }
}

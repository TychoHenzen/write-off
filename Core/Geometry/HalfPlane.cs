using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// One side of a straight line in a part's plane: the points where <c>Dot(Normal, point) + Offset</c> is 0 or more. The
/// normal has unit length, so that value is the point's distance from the line in metres.
/// </summary>
public readonly record struct HalfPlane(Vector2 Normal, float Offset)
{
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    /// <summary>The other side of the same line.</summary>
    public HalfPlane Opposite => new(-this.Normal, -this.Offset);

    /// <summary>How far inside <paramref name="point"/> lies, in metres. It is negative outside.</summary>
    public float Depth(Vector2 point) => Vector2.Dot(this.Normal, point) + this.Offset;
}

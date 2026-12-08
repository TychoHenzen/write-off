using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>An axis-aligned box: its center and its full size along each axis, in metres.</summary>
public readonly record struct Box(Vector3 Center, Vector3 Size)
{
    /// <summary>The smallest box that holds every one of <paramref name="points"/>.</summary>
    /// <exception cref="InvalidOperationException">There are no points.</exception>
    public static Box Around(IEnumerable<Vector3> points)
    {
        var listed = points.ToList();
        var min = listed.Aggregate(Vector3.Min);
        var max = listed.Aggregate(Vector3.Max);
        return new Box((min + max) / 2, max - min);
    }

    /// <summary>Whether <paramref name="point"/> lies in the box. A point on a face counts.</summary>
    public bool Contains(Vector3 point)
    {
        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        var reach = Vector3.Abs(point - this.Center) * 2;
        return reach.X <= this.Size.X && reach.Y <= this.Size.Y && reach.Z <= this.Size.Z;
    }

    /// <summary>Whether the two boxes share some space. Boxes that only touch do not.</summary>
    public bool Overlaps(Box other)
    {
        var apart = Vector3.Abs(this.Center - other.Center) * 2;
        var reach = this.Size + other.Size;
        return apart.X < reach.X && apart.Y < reach.Y && apart.Z < reach.Z;
    }

    /// <summary>The point of the box nearest <paramref name="point"/>: the point itself when it lies inside.</summary>
    public Vector3 ClosestPoint(Vector3 point)
    {
        var half = this.Size / 2;
        return Vector3.Clamp(point, this.Center - half, this.Center + half);
    }
}

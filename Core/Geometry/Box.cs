using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>An axis-aligned box: its center and its full size along each axis, in metres.</summary>
public readonly record struct Box(Vector3 Center, Vector3 Size)
{
    /// <summary>Whether <paramref name="point"/> lies in the box. A point on a face counts.</summary>
    public bool Contains(Vector3 point)
    {
        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        var reach = Vector3.Abs(point - this.Center) * 2;
        return reach.X <= this.Size.X && reach.Y <= this.Size.Y && reach.Z <= this.Size.Z;
    }
}

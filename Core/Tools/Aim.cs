using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// Where the crosshair lands on the ship: the part it hits, and the point, in metres in the ship's frame. Also the
/// view's right-hand direction in that frame: a slice runs at right angles to it, straight up the view.
/// </summary>
public sealed record Aim(PartId Part, Vector3 Point, Vector3 Right)
{
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    /// <summary>The slice through the aimed part that runs straight up the view through the crosshair.</summary>
    public PartSlice Slice => new(this.Part, new Plane(this.Right, -Vector3.Dot(this.Right, this.Point)));
}

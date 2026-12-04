using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// Where the crosshair lands on the ship: the part it hits, and the point, in metres in the ship's frame. Also the
/// view's right-hand direction in that frame: a slice runs at right angles to it, straight up the view.
/// </summary>
public sealed record Aim(PartId Part, Vector3 Point, Vector3 Right)
{
    /// <summary>
    /// The slice the cutter would make through the aimed part. It runs straight up the view through the crosshair,
    /// unless the tool hand holds the plane of a slice already under way.
    /// </summary>
    public PartSlice Slice { get; init; } = new(Part, new Plane(Right, -Vector3.Dot(Right, Point)));

    // A slice goes straight through the part, along where its plane meets the part's middle. A view tipped against the
    // part meets the aimed face to one side of that, so the plane moves until the cut runs under the crosshair.
    internal Aim OnFace(StructureGraph graph)
    {
        var shape = graph.Part(this.Part).Shape;
        var plane = this.Slice.Plane;
        var shift = Vector3.Dot(plane.Normal, shape.Normal) * shape.FaceDepthToward(this.Point);
        return this with { Slice = this.Slice with { Plane = new Plane(plane.Normal, plane.D + shift) } };
    }

    // While the use key stays down on one part, the slice keeps the plane it started on, so drifting loses no work.
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    internal Aim Holding(WorkProgress? progress) =>
        progress?.Job is SliceJob going && going.Slice.Part == this.Part ? this with { Slice = going.Slice } : this;
}

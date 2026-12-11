using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// The rule the pitting and ice crust passes draw by (<c>Game/Ship/Outdoors.gdshaderinc</c>), for the tests: a point of
/// a part's surface faces space unless the point <see cref="Weathering.Reach"/> out from it lies in one of the spaces
/// the part borders.
/// </summary>
internal static class Weathered
{
    /// <summary>
    /// Whether the face of <paramref name="part"/>'s box that faces <paramref name="outward"/>, an axis, faces space
    /// at its point that lies at <paramref name="near"/> along the other two axes.
    /// </summary>
    public static bool FacesSpace(Part part, Vector3 outward, Vector3 near)
    {
        var bounds = part.Shape.Bounds();
        var axis = Vector3.Abs(outward);
        var face = bounds.Center + (outward * bounds.Size / 2);
        var at = (near * (Vector3.One - axis)) + (face * axis);
        return !part.Indoors.Any(room => room.Contains(at + (outward * Weathering.Reach)));
    }
}

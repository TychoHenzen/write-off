using System.Linq;
using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Stress;

/// <summary>
/// Breaks a ship into free pieces through the same changes the tools make, for the physics checks: every joint but
/// the welds inside each ring is cut, and plates can be sliced in half again and again.
/// </summary>
public static class Breakup
{
    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

    /// <summary>
    /// Cuts every joint but the welds between two parts other than the keel. Each ring of frames floats off as one
    /// welded cluster, and each plate and component floats off on its own.
    /// </summary>
    public static void Unbolt(ShipView ship)
    {
        var keel = ship.Graph.Keel;
        var cuts = ship.Graph.Joints.Where(joint => joint.Kind != JointKind.Weld || joint.A == keel || joint.B == keel);
        foreach (var joint in cuts.ToList())
        {
            ship.Apply(Severing.Sever(ship.Graph, joint.Id, 0));
        }
    }

    /// <summary>Slices every plate in half across its longest side. A free plate becomes two free pieces.</summary>
    public static void HalvePlates(ShipView ship)
    {
        foreach (var plate in ship.Graph.Parts.Where(part => part.Kind == PartKind.Plate).ToList())
        {
            ship.Apply(Slicing.Slice(ship.Graph, new PartSlice(plate.Id, AcrossLongestSide(plate)), 0));
        }
    }

    // The plane square to the longest side of the part's bounds, through their middle. A plate spans that whole
    // side, so the plane always leaves some of it on each side.
    private static Plane AcrossLongestSide(Part part)
    {
        var bounds = part.Shape.Bounds();
        var normal = Axes.MaxBy(axis => Vector3.Dot(axis, bounds.Size));
        return new Plane(normal, -Vector3.Dot(normal, bounds.Center));
    }
}

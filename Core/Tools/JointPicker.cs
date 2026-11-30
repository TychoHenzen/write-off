using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// Where the crosshair lands on the ship: the part it hits, and the point, in metres in the ship's frame.
/// </summary>
public sealed record Aim(PartId Part, Vector3 Point);

/// <summary>Finds the joint a tool works on.</summary>
public static class JointPicker
{
    /// <summary>
    /// The joint holding the aimed part that lies nearest the aimed point, within <paramref name="radius"/> metres,
    /// or null when none is that close. Of two equally near joints the one with the lower id wins.
    /// </summary>
    public static Joint? Nearest(StructureGraph graph, Aim aim, float radius) =>
        graph.JointsOf(aim.Part)
            .Select(joint => (joint, distance: Vector3.Distance(joint.Position, aim.Point)))
            .Where(candidate => candidate.distance <= radius)
            .OrderBy(candidate => candidate.distance)
            .ThenBy(candidate => candidate.joint.Id.Value)
            .Select(candidate => candidate.joint)
            .FirstOrDefault();
}

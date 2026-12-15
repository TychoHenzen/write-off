using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>The loose things a room holds: furniture and cargo that stand on a deck on bolts alone.</summary>
internal static class Props
{
    /// <summary>
    /// The prop inside a room that <paramref name="cut"/> blew out, standing straight in front of
    /// <paramref name="opening"/> on its side of the room, that lies nearest the cut, or null when there is none. A
    /// prop holding a fluid is no prop here, so freeing one never lights a fire.
    /// </summary>
    public static Part? Before(Severance cut, Opening opening) => opening.Plate is null
        ? null
        : cut.Graph.Parts
            .Where(part => IsProp(cut.Graph, part) && Beside(cut, part, opening))
            .MinBy(part => Vector3.DistanceSquared(part.Shape.Centroid, cut.Severed.Position));

    private static bool IsProp(StructureGraph graph, Part part) =>
        part.Kind == PartKind.Component && part.Fluids.Count == 0 && graph.JointsOf(part.Id) is { Count: > 0 } joints &&
        joints.All(joint => joint.Kind == JointKind.Bolt && graph.Part(joint.Other(part.Id)).Kind == PartKind.Plate);

    // In front of the hole, on its side of the room, so nothing but the room's own air is in the prop's way.
    private static bool Beside(Severance cut, Part part, Opening opening)
    {
        var at = part.Shape.Centroid;
        return opening.Fronts(at) &&
            cut.BlownSpaces.Any(space => space.Contains(at) && Vector3.Dot(at - space.Center, opening.Outward) > 0);
    }
}

using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>What the air of a room does as it rushes out through a cut.</summary>
public static class Blowout
{
    /// <summary>
    /// The velocity, in metres a second in the ship's frame, that <paramref name="cut"/> gives what floats at
    /// <paramref name="at"/>, such as the player or a loose piece. What is inside a room that blew out is thrown out
    /// through the hole, and what is outside it, within the blast's reach of the cut, is driven away from it. Zero for
    /// anything farther, and when the cut blew nothing out.
    /// </summary>
    public static Vector3 Shove(Severance cut, Vector3 at, HazardTunables hazards)
    {
        if (!cut.BlewOut)
        {
            return Vector3.Zero;
        }

        var inside = cut.BlownSpaces.Any(space => space.Contains(at));
        var reached = inside || Vector3.Distance(at, cut.Severed.Position) <= hazards.BlastReach;
        var hole = Opening.Of(cut);
        Func<Vector3, Vector3> drive = inside ? hole.Through : hole.Away;
        return reached ? drive(at) * hazards.BlastSpeed : Vector3.Zero;
    }

    /// <summary>
    /// How fast the piece that <paramref name="cut"/> itself set loose flies, in metres a second in the ship's frame.
    /// Zero when the cut set nothing loose, or blew nothing out.
    /// </summary>
    public static Vector3 Flung(Severance cut, HazardTunables hazards) =>
        cut.BlewOut ? Flung(Opening.Of(cut), cut, hazards) : Vector3.Zero;

    /// <summary>
    /// The cuts the air makes after <paramref name="cut"/> blew a room out, in the order the ship takes them: it tears
    /// off the plate of the room's shell that the cut opened, and the loose prop nearest the cut that stands in front
    /// of the hole, so the prop flies out through it. Each leaves no slag.
    /// </summary>
    public static IReadOnlyList<Torn> Tear(Severance cut, HazardTunables hazards)
    {
        if (!cut.BlewOut)
        {
            return [];
        }

        var opening = Opening.Of(cut);
        var torn = new[] { opening.Plate, Props.Before(cut, opening)?.Id }.OfType<PartId>();
        var joints = torn.SelectMany(part => cut.Graph.JointsOf(part)).Select(joint => joint.Id).Distinct();
        return [.. Chain(cut.Graph, joints).Select(tear => new Torn(tear, Flung(opening, tear, hazards)))];
    }

    // The torn plate flies out along the air, and a prop flies to the hole and out through it.
    private static Vector3 Flung(Opening opening, Severance freed, HazardTunables hazards)
    {
        if (freed.Split is not { } split)
        {
            return Vector3.Zero;
        }

        var piece = freed.Graph.PieceOf(split.Leaving[0]);
        var plate = piece.Parts.Any(part => part.Id == opening.Plate);
        return (plate ? opening.Outward : opening.Through(piece.CenterOfMass)) * hazards.BlastSpeed;
    }

    private static List<Severance> Chain(StructureGraph graph, IEnumerable<JointId> joints)
    {
        var cuts = new List<Severance>();
        foreach (var joint in joints)
        {
            cuts.Add(Severing.Sever(cuts.Count == 0 ? graph : cuts[^1].Graph, joint, 0));
        }

        return cuts;
    }
}

using System.Globalization;
using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>Turns a loaded ship file into its structure graph.</summary>
public static class ShipAssembly
{
    /// <summary>
    /// Builds the graph, with every part pulled in by the part clearance. Fails when a part is too small for that
    /// clearance, a joint sits too far from a part it holds, or a part is not connected to the keel.
    /// </summary>
    /// <param name="ship">A ship file that passed its own checks.</param>
    /// <param name="tunables">The structure tunables.</param>
    /// <param name="source">The ship file's name, used in error messages.</param>
    /// <exception cref="InvalidDataException">The ship cannot be assembled.</exception>
    public static StructureGraph Assemble(ShipDefinition ship, StructureTunables tunables, string source)
    {
        var gap = 2 * tunables.PartClearance;
        var tooThin = ship.Parts.Where(part => MinComponent(part.Size) <= gap);
        TuningJson.ThrowIfAny(tooThin.Select(part => $"{part.Id} is thinner than twice the part clearance"), source);
        var parts = ship.Parts.Select(part => new Part
        {
            Id = new PartId(part.Id),
            Kind = part.Kind,
            Shape = part.Slab?.ToPrism(gap) ?? Prism.FromBox(part.Center, part.Size - new Vector3(gap)),
            Composition = part.Materials,
            Condition = part.Condition ?? 1,
            Fluids = part.Fluids ?? [],
            Look = part.Look ?? "",
            Front = part.Front ?? PartFront.Room,
            SliceLook = part.SliceLook ?? "",
            Marks = part.Marks ?? [],
            Indoors = Weathering.Bordered(ship.Indoors ?? [], part),
            Pressurised = Weathering.Bordered(ship.Pressurised ?? [], part),
            Signs = part.Signs ?? [],
            Registry = part.Registry ?? "",
            Papers = part.Papers ?? [],
            Evidence = part.Evidence ?? [],
            Roster = part.Roster ?? [],
        });
        var graph = new StructureGraph(new PartId(ship.Keel), parts, ship.Joints.Select(ToJoint));
        TuningJson.ThrowIfAny(LooseJoints(graph, tunables.JointTolerance).Concat(Unreached(graph)), source);
        return graph;
    }

    private static Joint ToJoint(JointDefinition joint, int number) => new()
    {
        Id = new JointId(number),
        Kind = joint.Kind,
        A = new PartId(joint.A),
        B = new PartId(joint.B),
        Position = joint.At,
    };

    private static IEnumerable<string> LooseJoints(StructureGraph graph, float tolerance) =>
        from joint in graph.Joints
        from end in new[] { joint.A, joint.B }
        let distance = graph.Part(end).Shape.DistanceTo(joint.Position)
        where distance > tolerance
        select string.Create(CultureInfo.InvariantCulture, $"joint {joint.Id} is {distance:0.###} m from {end}");

    private static IEnumerable<string> Unreached(StructureGraph graph)
    {
        var reached = graph.ConnectedTo(graph.Keel);
        var loose = graph.Parts.Select(part => part.Id).Where(id => !reached.Contains(id)).ToList();
        return loose.Count == 0 ? [] : [$"not connected to the keel: {string.Join(", ", loose)}"];
    }

    private static float MinComponent(Vector3 value) => MathF.Min(value.X, MathF.Min(value.Y, value.Z));
}
